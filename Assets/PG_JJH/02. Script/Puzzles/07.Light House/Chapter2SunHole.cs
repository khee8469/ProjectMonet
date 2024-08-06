using Jc;
using UnityEngine;

public class Chapter2SunHole : PaintRewardPuzzle
{
    
    [Header("스카이박스 변경 사항 ")]
    [Tooltip("자신의 skyboxMaterial")]
    [SerializeField] public Material skyBoxMaterial;

    [Tooltip("스프라이트 -> Moon 스프라이트가 붙어 있는 부모 게임 오브젝트--> 패널과 같이 On Off")]
    public GameObject moonPanel;

    [SerializeField]
    [Tooltip("씬의 다이렉트 라이트 -> baking X! ")]
    private Light directionalLight;

    [Tooltip("태양 오브젝트")]
    public GameObject sunObject;


    [Header("변경 시켜 줄 스카이박스의 값")]
    [Tooltip("스카이박스 컬러 색깔 -> 어둡게 만들어주는 색깔 ")]
    [SerializeField] private Color color = new Color(176 / 255f, 176 / 255f, 176 / 255f);

    [Tooltip("스카이박스 Exposure")]
    [SerializeField] private float exposure = 1f;

    [Tooltip("어두운 상태의 스카이 박스 Color")]
    [SerializeField] private Color darkColor = new Color(35 / 255f, 35 / 255f, 35 / 255f);

    [Tooltip("어두운 상태의 Exposure")]
    [SerializeField] private float darkExposure = 0.6f;

    [Tooltip("상 하 버튼 카운트")]
    [SerializeField] private int upDownCount;

    public int UpDownCount { get { return upDownCount; } set { upDownCount = value; } }


    [Tooltip("좌 우 버튼 카운트")]
    [SerializeField] private int leftRightCount;

    public int LeftRightCount { get { return leftRightCount; } set { leftRightCount = value; } }

    [Header("사운드 및 이펙트")]
    [Tooltip("퍼즐 완료 이펙트")]
    [SerializeField] private GameObject clearEffect;


    /*[Tooltip("스프라이트 -> Sun 스프라이트")]
    [SerializeField] private Sprite sunSprite; // 낮 용 --> Sun 스프라이트 */

    // moon이 스프라이트 인데 갑자기 구체를 멀리 생성하는 것 도 너무 어색할 듯 함.
    // 스카이 박스만 바꾸는 거는 어떤지 싶음. -> 태양 위치를 대충이라도 맞춰두고 

    private void Awake()   // 렌더러가 아니라 sprite 상태 ++ 가까이 옮겼기 때문에 ... 
    {
        
        moonPanel.SetActive(false); // 일단 시작 시에는 패널을 무조건 꺼두기. 
        if (sunObject != null)
        {
            sunObject.SetActive(false);
        }

        // 시작 시 0 으로 count 초기화 
        upDownCount = 0;
        leftRightCount = 0;
    }

    public void MoonChange(bool boolean)
    {
        if (moonPanel != null)
            moonPanel.SetActive(boolean);
    }

    public void SunChange(bool boolean)
    {
        if (sunObject != null)
            sunObject.SetActive(boolean);
    }

    public void DarkSkyBox()
    {
        if (skyBoxMaterial != null)
        {
            skyBoxMaterial.SetColor("_Tint", darkColor);
            skyBoxMaterial.SetFloat("_Exposure", darkExposure);
        }
    }

    // OnClear 퍼즐 
    public override void OnClearPuzzle()
    {
        base.OnClearPuzzle();
        ClearHouse();
    }

    public void ClearHouse()
    {
        MoonChange(false);
        SunChange(true);
        if (skyBoxMaterial != null)
        {
            skyBoxMaterial.SetColor("_Tint", color);
            skyBoxMaterial.SetFloat("_Exposure", exposure);
        }

        directionalLight.intensity = 1.0f;
        Debug.Log("등대 온클리어");
    }



}
