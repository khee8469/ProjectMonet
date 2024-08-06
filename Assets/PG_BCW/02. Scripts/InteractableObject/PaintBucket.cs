using Jc;
using JJH;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class PaintBucket : InteractObject
{
    // 얘가 진짜 잡히는 물감이고 paint는 생성되는 물감임. 

    [Space(5)]
    [Header("커스텀 컴포넌트")]
    [Tooltip("생성 할 물감 색상")]
    [SerializeField]
    private PaintTypeEnum color;
    [Tooltip("물감 프리펩")]
    [SerializeField]
    private Paint paint;
    [Tooltip("물감 생성 위치")]
    [SerializeField]
    private Transform SpawnPosition;

    [Tooltip("자신의 아이템 ID")]
    [SerializeField] int paintItemID;
    public int PaintItemID
    {
        get { return paintItemID; }
    }

    [Tooltip("각자 자신이 가지고 있는 컬러의 상태")]
    [SerializeField] private Color myColor;

    [Tooltip("컬러 데이터 스크립터블 오브젝트")]
    public PaintTypeManager paintTypeManager;

    [Header("컬러 관련 데이터")]
    [Tooltip("컬러 열거형을 설정함.")]
    public PaintTypeEnum paintType;

    [Tooltip("시작 포지션 저장")]
    public Vector3 startPosition;

    [Tooltip("시작 로테이션 저장")]
    public Quaternion startRotation;

    [Tooltip("물감을 잡거나 놓쳤을 때의 사운드")]
    [SerializeField] private int drawSound1 = 5200046;

    [Tooltip("물감을 짤 때의 사운드 -> 물감 생성 // 일단 물감 생성을 안하니까 빼보자.")]
    [SerializeField] private int drawSound2 = 5200047;

    protected override void OnEnable() // 자신이 켜 졌을 때 
    {
        base.OnEnable();
        if (paintTypeManager != null)
        {
            myColor = paintTypeManager.GetColorByType(color);
            //GetComponent<Renderer>().material.color = myColor; 마테리얼 색깔 변경 중지. 
        }

        // 자기 포지션 위치 저장해둬야함. 

        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    private void Start()
    {
        if (paintTypeManager != null)
        {
            myColor = paintTypeManager.GetColorByType(color);
            //GetComponent<Renderer>().material.color = myColor;
        }
    }

    



    //물감나오는거 구현 --> 어차피 무조건 제스처 에서만 생성되는 놈임.
    public void PaintPlay()
    {
        Paint paintPrefab = Instantiate(paint, SpawnPosition.position, Quaternion.identity);
        paintPrefab.paintType = color;
        Manager.Sound.PlaySFX(drawSound2);
        
    }

    public void PaintStop()
    {
        //paintParticle.Stop();
    }


    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        base.OnSelectEntering(args);
        Manager.Sound.PlaySFX(drawSound1);
    }


    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        transform.position = startPosition;
        transform.rotation = startRotation;

        Manager.Sound.PlaySFX(drawSound1);

    }


    //레이를 쏴서 아래가 팔렛트면 물감을 생성한다

}
