using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using JJH;
using UnityEngine.UI;
using UnityEngine.ProBuilder.MeshOperations;

namespace Jc
{
    public class PhotoFrame : InteractObject
    {

        [Header("에디터 세팅")]
        [SerializeField]
        private GameObject grabbedFrame;    // 그랩 시 프레임
        [SerializeField]
        private GameObject originFrame;     // 기존 프레임
        [SerializeField]
        private MeshRenderer meshRenderer;  // 액자의 배경으로 사용될 쿼드 메시
        [SerializeField]
        private Animator anim;
        [SerializeField]
        private Rigidbody rigid;
        [SerializeField]
        private Collider col;

        [SerializeField]
        private float bazierTime;
        [SerializeField]
        private float activeTime;
        [SerializeField]
        private Transform upPosTransform;
        [SerializeField]
        private Transform downPosTransform;
        [SerializeField]
        private Transform endPosTransform;
        [SerializeField]
        private GameObject particle;

        [SerializeField]
        private float selectedAlpha;        // 셀렉된 상태의 알파값

        [Tooltip("활성화 데이터")]
        [SerializeField]
        private PosRotPair activeData;

        [Tooltip("시네마틱 이벤트 재생시간")]
        [SerializeField]
        private float cinematicTime;

        [Tooltip("하이라이팅 할 머터리얼 ")]
        [SerializeField]
        private Material highlightMT;       // 액자를 하이라이팅 할 머터리얼

        [Tooltip("하이라이팅 할 색상")]
        [SerializeField]
        private Color highlightingColor;    // 하이라이팅 머터리얼 색상
        private Color originMTColor;          // 기존 머터리얼 색상

        [SerializeField]
        private Image screenImage;         // 스크린 이미지 
        [SerializeField]
        private Color originIMGColor;       // 스크린 이미지 기본색상
        [SerializeField]
        private Color fadeOutIMGColor = new Color(1,1,1,0);

        [Tooltip("페이드 아웃 머터리얼")]
        [SerializeField]
        private Material fadeOutMT;
        private Color fadeOutColor = new Color(0, 0, 0, 0);

        private Material originMT;          // 액자의 기본 머터리얼 (하이라이팅 - 기본 - 하이라이팅)

        [Header("착시 적용 시 활성화 할 오브젝트 리스트")]
        [SerializeField]
        public List<GameObject> activableList;

        [Header("착시 적용 시 비활성화 할 오브젝트 리스트")]
        [SerializeField]
        public List<GameObject> disActivableList;

        private bool isActive = false;
        public bool IsActive { get { return isActive; } set { isActive = value; } }

        public bool IsGrabbed   // isGrabbed 프로퍼티
        {
            get { return isGrabbed; }
            set { isGrabbed = value; }
        }

        private Coroutine highligtingRoutine;
        private Transform mainCamTr;
        [SerializeField]
        private Transform originTr;


        [Header("힌트 오브젝트")]
        [SerializeField]
        private GameObject socketFrame;

        [Header("밸런싱")]
        [SerializeField]
        private Vector3 originPos;
        [SerializeField]
        private Quaternion originRot;

        protected override void Awake()
        {
            base.Awake();
            grabType = GrabType.Ray;

            // 원본 머터리얼을 캐싱
            originMT = meshRenderer.sharedMaterial;
            originMTColor = originMT.color;
            mainCamTr = Camera.main.transform;
            // 원본 이미지 색상 캐싱
            originIMGColor = screenImage.color;

            // 최초 위치 설정
            originPos = originTr.position;
            originRot = originTr.rotation;
        }

        private void Update()
        {
            if (isGrabbed && !isActive)
            {
                // 오브젝트를 메인 카메라 시점에 고정
                transform.position = mainCamTr.position + mainCamTr.forward;
                transform.forward = mainCamTr.forward;
            }
        }

        private const int EnableSFX = DataID.PUZZLE_SFX + 42;           // 생성
        private const int EnableSettingSFX = DataID.PUZZLE_SFX + 43;    // 생성 및 잡기 활성화
        private const int CoroutineSFX = DataID.PUZZLE_SFX + 45;        // 반짝이는 소리
        private const int FailSFX = DataID.PUZZLE_SFX + 4;
        private const int SuccessSFX = DataID.PUZZLE_SFX + 44;  // 소켓 성공 사운드

        public void ActiveEvent()
        {
            StartCoroutine(ActiveRoutine());
        }

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            rigid.isKinematic = false;
            base.OnSelectEntered(args);
            socketFrame.SetActive(true);
            // 프레임 오브젝트를 변경 (XR Visual Feedback을 사용하지 않는 오브젝트로 변경)
            grabbedFrame.SetActive(true);
            originFrame.SetActive(false);

            meshRenderer.sharedMaterial = highlightMT;

            highlightMT.color = new Color(highlightMT.color.r, highlightMT.color.g, highlightMT.color.b, selectedAlpha);
            screenImage.color = new Color(screenImage.color.r, screenImage.color.g, screenImage.color.b, selectedAlpha);

            IsGrabbed = true;
        }
        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);
            socketFrame.SetActive(false);

            meshRenderer.sharedMaterial = originMT;
            highlightMT.color = originMTColor;    // 머터리얼 색상 원복

            highlightMT.color = new Color(highlightMT.color.r, highlightMT.color.g, highlightMT.color.b, 1f);
            screenImage.color = new Color(screenImage.color.r, screenImage.color.g, screenImage.color.b, 1f);

            grabbedFrame.SetActive(false);
            originFrame.SetActive(true);

            IsGrabbed = false;

            StartCoroutine(CheckSocketRoutine());
        }

        // 놓여진 후 일정시간 뒤 활성화 되어있는지를 체크
        IEnumerator CheckSocketRoutine()
        {
            yield return new WaitForSeconds(0.05f);
            // 활성화되어있지 않고 공중에 떠 있는 경우
            if(!isActive && !isGrabbed)
            {
                Manager.Sound.PlaySFX(FailSFX);
                StartCoroutine(DisActivePhotoFrame());
            }
        }
        IEnumerator DisActivePhotoFrame()
        {
            // 이미지 애니메이션 출력
            //anim.SetTrigger("FadeOut");

            grabbedFrame.SetActive(true);
            originFrame.SetActive(false);

            // 페이드아웃용 머터리얼로 변경
            meshRenderer.sharedMaterial = fadeOutMT;
            Color startColor = new Color(originMTColor.r, originMTColor.g, originMTColor.b, selectedAlpha);
            float rate = 0f;
            while (rate < 1f)
            {
                rate += Time.deltaTime * 1.5f;
                fadeOutMT.color = Color.Lerp(startColor, fadeOutColor, rate);
                screenImage.color = Color.Lerp(startColor, fadeOutIMGColor, rate);
                yield return null;
            }

            //grabbedFrame.SetActive(false);
            //originFrame.SetActive(true);
            screenImage.color = originIMGColor;
            meshRenderer.sharedMaterial = originMT;
            transform.position = originPos;
            transform.rotation = originRot;
            rigid.isKinematic = true;
            yield return null;
        }

        // 액자 활성화 액션 실행
        public IEnumerator ActivePhotoFrame()
        {
            // 이미지 애니메이션 출력
            anim.SetTrigger("FadeOut");

            Manager.Sound.PlaySFX(SuccessSFX);
            // 페이드아웃용 머터리얼로 변경
            meshRenderer.sharedMaterial = fadeOutMT;
            float rate = 0f;
            while (rate < 1f)
            {
                rate += Time.deltaTime / 0.9f;
                fadeOutMT.color = Color.Lerp(originMTColor, fadeOutColor, rate);
                screenImage.color = Color.Lerp(originIMGColor, fadeOutIMGColor, rate);
                yield return null;
            }

            if (activableList != null && activableList.Count > 0)
            {
                // 그림과 치환된 오브젝트 활성화
                foreach (GameObject go in activableList)
                    go.SetActive(true);
            }

            if (disActivableList != null && disActivableList.Count > 0)
            {
                // 충돌체 등 비활성화 할 오브젝트를 비활성화
                foreach (GameObject go in disActivableList)
                    go.SetActive(false);
            }
        }

        // 액자 활성화 루틴 실행
        private IEnumerator ActiveRoutine()
        {
            Manager.Sound.PlaySFX(EnableSFX);
            // 페이드인 진행

            // 페이드인 용 머터리얼로 변경
            meshRenderer.sharedMaterial = fadeOutMT;
            float rate = 0f;
            while (rate < 1f)
            {
                rate += Time.deltaTime / 0.9f;
                fadeOutMT.color = Color.Lerp(fadeOutColor,originMTColor, rate);
                screenImage.color = Color.Lerp(fadeOutIMGColor, originIMGColor, rate);
                yield return null;
            }
            meshRenderer.sharedMaterial = originMT;

            particle.gameObject.SetActive(true);
            StartCoroutine(ParticleRoutine());
            col.enabled = false;
            yield return new WaitForSeconds(1.5f);

            // 베지어 곡선 응용
            Vector3 p0 = transform.position;
            Vector3 p1 = upPosTransform.position;
            Vector3 p2 = Vector3.Lerp(upPosTransform.position, downPosTransform.position, 0.5f);
            Vector3 p3 = downPosTransform.position;
            Vector3 p4 = endPosTransform.position;
            Quaternion r0 = transform.rotation;
            Quaternion r1 = upPosTransform.rotation;
            Quaternion r2 = Quaternion.Lerp(upPosTransform.rotation, downPosTransform.rotation, 0.5f);
            Quaternion r3 = downPosTransform.rotation;
            Quaternion r4 = endPosTransform.rotation;

            Manager.Sound.PlaySFX(CoroutineSFX);

            rate = 0f;
            while(rate < 1f)
            {
                Vector3 pos1 = Vector3.Lerp(p0, p1, rate);
                Vector3 pos2 = Vector3.Lerp(p1, p2, rate);
                Quaternion rot1 = Quaternion.Lerp(r0, r1, rate);
                Quaternion rot2 = Quaternion.Lerp(r1, r2, rate);
                transform.position = Vector3.Lerp(pos1, pos2, rate);
                transform.rotation = Quaternion.Lerp(rot1, rot2, rate);
                rate += Time.deltaTime / bazierTime;
                yield return null;
            }
            transform.position = p2;
            transform.rotation = r2;

            rate = 0f;
            while (rate < 1f)
            {
                Vector3 pos1 = Vector3.Lerp(p2, p3, rate);
                Vector3 pos2 = Vector3.Lerp(p3, p4, rate);
                Quaternion rot1 = Quaternion.Lerp(r2, r3, rate);
                Quaternion rot2 = Quaternion.Lerp(r3, r4, rate);
                transform.position = Vector3.Lerp(pos1, pos2, rate);
                transform.rotation = Quaternion.Lerp(rot1, rot2, rate);
                rate += Time.deltaTime / activeTime;
                yield return null;
            }

            transform.position = p4;
            transform.rotation = r4;
            rigid.velocity = Vector3.zero;
            particle.gameObject.SetActive(false);
            Manager.Sound.PlaySFX(EnableSettingSFX);
            col.enabled = true;
        }

        private IEnumerator ParticleRoutine()
        {
            while(particle.gameObject.activeSelf)
            {
                particle.transform.position = transform.position;
                yield return Time.deltaTime;
            }
        }
    }
}
