using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
namespace JJH  // 캔버스(그림 그려지는 곳 ) 에 붙을 스크립트. --> 차라리 진짜 이미지에 붙이는 방법으로 가보자. 실제 그림에 붙는 친구들 
{
    // 자신의 알파값이 1F로 증가할 때 같은 ENUM인 친구들을 찾아서 걔네도 같이 알파값을 업데이트 해줘야한다. 
    public enum DrawBoardNumber
    {
        // 0 1 2 3 
        Compartment1, Compartment2, Compartment3, Compartment4, Finished, END, NotLobby
    }

    [RequireComponent(typeof(SpriteRenderer))]
    public class DrawObjectManager : MonoBehaviour, IComparable<DrawObjectManager>
    {
        /*[Header("퍼즐 매니저 에디터 세팅")]
        [SerializeField]
        private PuzzleManager puzzle;
        [SerializeField]
        private int puzzleIndex;*/

        public List<LineRenderer> lineRenderers = new List<LineRenderer>();

        //[Header("캔버스 구분 열겨형 변수")]
        [Tooltip("스테이지 별 캔버스 구분")]
        [SerializeField] public DrawBoardNumber drawBoardNumber;

        [Tooltip("결국은 이거 구분해주려면 고유한 ID가 있어야 하네... --> 0번 부터 시작해야함.")]
        [SerializeField] public int DrawID;


        [Header("각 드로우판의 컬러타입 지정")]
        [Tooltip("각 컬러타입에 맞는 마테리얼 color만 색칠 할 수 있도록")]
        [SerializeField]
        public List<Color> boardColorTypeList = new List<Color>();

        [Tooltip("자신의 컬러타입")]
        [SerializeField]
        public Color myColor;

        public Color ObjectMyColor { get { return myColor; } private set { myColor = value; } }

        [Header("스프라이트 이미지 관련")]
        [SerializeField] SpriteRenderer spriteRenderer;
        [SerializeField] Texture2D texture;
        [Tooltip("스프라이트의 실제 월드 크기의 가로")]
        [SerializeField] private float worldWidth;
        [Tooltip("스프라이트 실제 월드 크기의 세로")]
        [SerializeField] private float worldHeight;

        [Tooltip("채워진 부분")]
        [SerializeField] private float filledArea = 0f;
        [Tooltip("스프라이트의 전체 구역의 크기")]
        [SerializeField] private float totalArea = 0f;
        [Tooltip("투명한 부분을 제외한 구역의 크기")]
        [SerializeField] private float nonTransparentArea;

        [Tooltip("동일 부분을 체크할 해시셋")]
        [SerializeField]
        private HashSet<Vector2Int> checkPointsSet;
        [Tooltip("좌표 보정 값 float값 보정위함")]
        [SerializeField] private float tolerance = 0.02f;

        [Tooltip("스크립터블 오브젝트 공유")]
        [SerializeField] public PaintTypeManager paintTypeManager;

        [Tooltip("색깔상태 스크립터블 오브젝트와 연계되어있음. ")]
        [SerializeField] public PaintTypeEnum currentPaintType;

        [Tooltip("그림 완성 매니저 참조")]
        [SerializeField] private DrawingCompleteManager drawingCompleteManager;

        [Tooltip("Pen 참조 해두자..")]
        [SerializeField] private Pen pen;

        [Tooltip("자신의 콜라이더 배열")]
        [SerializeField] private Collider[] myColliderArray;

        [Tooltip("이벤트에 자신의 컬러를 체크하고 콜라이더를 on off 하는 함수를 할당한다.")]
        public static UnityEvent<PaintTypeEnum> colorChangeEvent = new UnityEvent<PaintTypeEnum>();

        [Header("참조 해 둘 그림 물감")]
        [Tooltip("자신이 완성되면 꺼줄 그림물감")]
        [SerializeField] private PaintBucket paint;

        [Header("사운드 및 이펙트 관련")]
        [Tooltip("그림 파트 부분 완성 되었을 때의 사운드")]
        [SerializeField] private int drawSound_7 = 5200052;

        [Tooltip("파티클 재생 시켜 줄 위치들 -> 1챕터 당 하나의 위치 잡아주자.")]
        [SerializeField] private Transform Part_particlePos;

        private void Awake()
        {
            checkPointsSet =
            new HashSet<Vector2Int>();

            if(Part_particlePos != null)
            {
                Part_particlePos.gameObject.SetActive(false);
            }     
        }

        private void Start()
        {
            if (drawBoardNumber != DrawBoardNumber.NotLobby)  // 로비가 아닌 곳에서 자신의 크기를 구할 필요가 없음. 
            {
                myColor = paintTypeManager.GetColorByType(currentPaintType);

                spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    texture = spriteRenderer.sprite.texture;

                    if (!texture.isReadable)
                    {
                        MakeTextureReadable(ref texture);
                    }
                }

                InitializeSpriteSize(); // 시작 시의 각자의 로컬 스케일 적용된 크기를 가져온다. 
                totalArea = worldHeight * worldWidth;
                nonTransparentArea = CalculateNonTransparentArea();  // 실제로 계산한 투명을 제외한 부분의 크기 

                myColliderArray = GetComponents<Collider>(); // 자신의 모든 콜라이더 배열 가져오기. pen의 컬러에 맞춰서 자신의 콜라이더를 꺼주고 켜준다. 

                if (pen != null)
                {
                    colorChangeEvent.AddListener(OnOffCollider);
                }
            }
        }

        private void OnOffCollider(PaintTypeEnum _paintTypeEnum)
        {
            if (currentPaintType == _paintTypeEnum) // 현재 pen의 색깔과 자신의 현재 색깔이 일치한다면
            {
                for (int i = 0; i < myColliderArray.Length; i++)
                {
                    myColliderArray[i].enabled = true;
                }
            }
            else // 일치하지 않으면 모든 paint object 들은 자신의 콜라이더 배열을 꺼준다. 
            {
                for (int i = 0; i < myColliderArray.Length; i++)
                {
                    myColliderArray[i].enabled = false;
                }
            }

        }

        //라인 렌더러를 리스트에 추가하는 함수 --> 삭제[ 할 때 어디의 list를 삭제할지 생각할 것. 또ㅓ는 하나로 합칠 것. 
        public void AddLineRenderer(LineRenderer lineRenderer, float penWidth)
        {
            // lineRenderers.Add(lineRenderer);
            UpdateFilledArea(lineRenderer, penWidth);

        }

        // 라인 렌더러를 리스트에서 제거하는 함수
        public void RemoveLineRenderer(LineRenderer lineRenderer)
        {
            // 여기서 리스트 리무브 대신 발동  -->리스 삭제를 코루틴 내부로 이동 
            LineRemove(lineRenderer);
        }

        private void InitializeSpriteSize()
        {
            // 텍스처의 크기 가져오기
            float textureWidth = spriteRenderer.sprite.rect.width;
            float textureHeight = spriteRenderer.sprite.rect.height;

            // 월드 크기로 변환 
            worldWidth = textureWidth / spriteRenderer.sprite.pixelsPerUnit;
            worldHeight = textureHeight / spriteRenderer.sprite.pixelsPerUnit;

            // lossy scale 사용 하지 말 것.

            worldWidth *= spriteRenderer.transform.localScale.x;
            worldHeight *= spriteRenderer.transform.localScale.y;

        }

        // 새로운 라인 렌더러의 영역을 계산하여 업데이트하는 함수 

        private void UpdateFilledArea(LineRenderer lineRenderer, float penWidth)
        {
            for (int i = 0; i < lineRenderer.positionCount - 1; i++)
            {
                Vector3 start = lineRenderer.GetPosition(i);
                Vector3 end = lineRenderer.GetPosition(i + 1);

                Vector2Int normalizedStart = NormalizePoint(start, tolerance);
                Vector2Int normalizedEnd = NormalizePoint(end, tolerance);

                if (checkPointsSet.Contains(normalizedStart) && checkPointsSet.Contains(normalizedEnd))
                {
                    continue;
                }

                checkPointsSet.Add(normalizedStart);
                checkPointsSet.Add(normalizedEnd);

                float width = penWidth;  // 라인 렌더러의 너비를 사용
                float segmentArea = CalculateSegmentArea(start, end, width);

                filledArea += segmentArea;
            }
        }

        private Vector2Int NormalizePoint(Vector3 point, float tolerance)
        {
            return new Vector2Int(Mathf.RoundToInt(point.x / tolerance),
                Mathf.RoundToInt(point.y / tolerance));


            // point.x 가 0.15 일 때 tolerance가 0.1 이면 0.15/0.1 -> 1.5 이므로 반올림int 하면 2가 된다.
            // point.x가 0.25 일 때 0.25 /0.1 이면 반올림int 하면 2가 된다. --> 0.15 와 0.25 가 같은 값이라고
            // 판단이 가능해진다. 대박사건!

        }

        // 두 점과 너비 사이를 사용하여 영역을 계산하는 함수
        private float CalculateSegmentArea(Vector3 start, Vector3 end, float width)
        {
            float length = Vector3.Distance(start, end);

            return length * width * 100;
        }

        // 스프라이트의 채워진 비율을 반환하는 함수
        public float GetFillPercentage() // 완성 되었는지 확인하는 함수 --> Pen 에서 부르고 있다. 
        {
            // 이 부분에서 Percent 체크를 할 때 --> fiil 대신 nonTransparentArea 사용해보기. 

            //return (filledArea / totalArea); // *10f 없앴음. 
            return (filledArea / nonTransparentArea);

        }


        // 그림이 그려졌을 때 부를 드로우 피니시드 함수 
        public void DrawFinished() // 열거형 drawingNumber를 int로 형변환 해서 넘겨줌 . 
        {
            drawingCompleteManager.DrawComplete((int)drawBoardNumber, true, DrawID);

            // 채색 완료 이펙트 및 채색 사운드 7 재생 
            Manager.Sound.PlaySFX(drawSound_7);
            StartCoroutine(PartEffectRoutine());

            if (paint!=null)
            {
                // 딕셔너리에 현재 페인트 id에 해당하는 페인트가 존재 한다면 
                if(Manager.PlayableData.itemInfoDataDic.ContainsKey(paint.PaintItemID))
                {
                    Debug.Log($"{paint.PaintItemID}");
                    Debug.Log($"{Manager.PlayableData.itemInfoDataDic[paint.PaintItemID]}");
                    paint.gameObject.SetActive(false);
                    Manager.Item.NotItemDataDicUseSucessItem(paint.PaintItemID);
                }
            }
        }

        private IEnumerator PartEffectRoutine()
        {
            Part_particlePos.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(2f);
            Part_particlePos.gameObject.SetActive(false);
            yield return null;

        }


        public void ImageAlphaUp()
        {
            // 여기서 루틴 돌리면서... bool 변수 바꿔주자.
            // 자신의 타입에 맞춰 --> static bool 바꿔주고... 거기서 이제 다 켜지는거 까지 확인해주고
            // 다 켜지면 (어차피 그려진 layer 바꿔주니까... 상관은 없을듯 하다. -->더이상 못그리는건 마찬가지임.)
            StartCoroutine((SpriteAlphaUpRoutine()));
        }

        public void LineRemove(LineRenderer lineRenderer)
        {
            StartCoroutine(RendererAlphaRoutine(lineRenderer));
        }

        private IEnumerator SpriteAlphaUpRoutine() //DrawObjectManager drawObjectManager
        {
            gameObject.layer = 0;
            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
            Color spriteColor = spriteRenderer.color;

            float duration = 2f; //2초간 알파값 변경 진행
            float elaspedTime = 0f;

            while (elaspedTime < duration)
            {
                elaspedTime += Time.deltaTime;
                float alpha = Mathf.Clamp01(elaspedTime / duration); // 0에서 1까지 점진적으로 증가

                spriteColor.a = alpha;
                spriteRenderer.color = spriteColor;
                yield return null;
            }

            spriteColor.a = 1f;
            spriteRenderer.color = spriteColor;

        }

        // 해당 오브젝트 뿐만이 아닌.. 같은 id? 등을 가진 다른 오브젝트가 있으면 걔네도 켜줘야함.

        private IEnumerator RendererAlphaRoutine(LineRenderer lineRenderer)  // 여기서 라인렌더러의 list가 어떤 역할을 하는거지? 역할이 있는건가? 그냥 Add Remove아니여?
        {
            // 생성된 라인렌더러의 마테리얼을 복제하여 생성 --> 원본 마테리얼에 영향이 가지 않도록
            Material materialInstance = Instantiate(lineRenderer.material);
            lineRenderer.material = materialInstance; //생성한 마테리얼로 변경 

            float duration = 2f; //2초간 알파값 변경 진행
            float elaspedTime = 0f;

            Color materialColor = materialInstance.color;

            // 초기 알파값
            float initialAlpha = materialColor.a;
            // 최종 알파값 (예: 0으로 설정하여 투명하게 만들기)
            float targetAlpha = 0f;

            while (elaspedTime < duration)
            {
                elaspedTime += Time.deltaTime;
                float t = elaspedTime / duration;

                // 알파값 보간
                float newAlpha = Mathf.Lerp(initialAlpha, targetAlpha, t);
                materialColor.a = newAlpha;
                materialInstance.color = materialColor;

                yield return null;
            }

            // 최종 알파값 설정
            materialColor.a = targetAlpha;
            materialInstance.color = materialColor;

            // lineRenderers.Remove(lineRenderer); // 여기서 list 삭제해주네?

            yield return null;
        }

        private float CalculateNonTransparentArea()
        {

            Color32[] pixels = texture.GetPixels32();
            int trasparentPixelCount = 0;

            foreach (var pixel in pixels)
            {
                if (pixel.a == 0) //알파값이 0 이면 완전히 투명한 픽셀. 
                {
                    trasparentPixelCount++;
                }
            }

            // 투명하지 않은 픽셀의 숫자를 계산
            float nonTransparentPixelCount = pixels.Length - trasparentPixelCount;

            // 스프라이트의 전체 영역 계산
            float spriteArea = worldWidth * worldHeight;

            // 투명하지 않은 부분의 실제 영역 계산 

            float realArea = spriteArea * (nonTransparentPixelCount / pixels.Length);
            return realArea;

        }

        // 픽셀 관련 기능 
        private void MakeTextureReadable(ref Texture2D texture)
        {
            RenderTexture renderTexture = RenderTexture.GetTemporary(
         texture.width,
         texture.height,
         0,
         RenderTextureFormat.Default,
         RenderTextureReadWrite.Linear);

            Graphics.Blit(texture, renderTexture);
            RenderTexture previous = RenderTexture.active;
            RenderTexture.active = renderTexture;

            Texture2D readableTexture = new Texture2D(texture.width, texture.height);
            readableTexture.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
            readableTexture.Apply();

            RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(renderTexture);

            texture = readableTexture;
        }

        public int CompareTo(DrawObjectManager other)
        {
            if (other == null) return 1;
            return DrawID.CompareTo(other.DrawID);
        }

        public void PercentReset()  // 그림 중단 시 그림의 퍼센트를 리셋한다.
        {
            filledArea = 0f; // 채워진 양 초기화.
        }


    }

}