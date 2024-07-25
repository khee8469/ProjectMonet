using EPOOutline;
using UnityEngine;
using UnityEngine.XR.Content.Interaction;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(Outlinable))]
public class CustomKnob : XRKnob, IInteractable
{
    // Base 먼저 실행 할 것 ! 

    [Header("커스텀 컴포넌트")]
    [Tooltip(" knob의 아웃라인 -> 자동할당")]
    [SerializeField] private Outlinable myOutline;

    [Tooltip("딸려 오는 거리 ")]
    [SerializeField] private float grabDistance = 3f;

    [Header("기본값 true : 반댓손 오브젝트를 SelectExit")]
    [SerializeField]
    protected bool isSingleGrab = true;

    [Header("양손 그랩 오브젝트인지?")]
    [SerializeField]
    protected bool isTwoHanded = false;

    [SerializeField]
    protected float grabDistanceThreshold;  // 그랩 최대거리
    public float GrabDistanceThreshold { get { return grabDistanceThreshold; } }


    protected override void Awake()
    {
        base.Awake();
        myOutline = GetComponent<Outlinable>();

        myOutline.ComplexMaskingMode = ComplexMaskingMode.ObstaclesMode;
        myOutline.DrawingMode = OutlinableDrawingMode.Normal;
        myOutline.OutlineLayer = 17; // 사실 크게 의미는 없는듯.
        myOutline.RenderStyle = RenderStyle.FrontBack; // 렌더러 스타일 
        myOutline.BackParameters.Enabled = false;
        myOutline.FrontParameters.BlurShift = 1f;
        myOutline.FrontParameters.DilateShift = 1f;

        myOutline.FrontParameters.Color = Color.white;
        myOutline.BackParameters.Color = Color.white;
        myOutline.enabled = false;
    }

    public override bool IsHoverableBy(IXRHoverInteractor interactor)
    {
        RaycastHit hit;
        if (Physics.Raycast(interactor.transform.position, interactor.transform.forward, out hit))
        {
            
            if (hit.transform == handle.transform)
            {
                Debug.Log("dd");
                return base.IsHoverableBy(interactor);
            }
        }
        return false;
    }


    protected override void OnHoverEntering(HoverEnterEventArgs args)
    {
        base.OnHoverEntering(args);
        XRBaseInteractor interactor = args.interactorObject as XRBaseInteractor;
        var lastHovered = interactor.interactablesHovered[interactor.interactablesHovered.Count - 1];
        var firstHovered = interactor.interactablesHovered[0];
        UpdateOutLine(args.interactorObject as IXRSelectInteractor, firstHovered);

    }

    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        Debug.Log("디버그");
    }

    protected override void OnHoverExiting(HoverExitEventArgs args)
    {
        base.OnHoverExiting(args);
        if (!isSelected)
        {
            myOutline.enabled = false;
        }
        // 내가 Exit을 했을 때 만약 firstHover가 남아 있으면 .... 그 때 아웃라인을 update 하면서 
        // 그 해당하는 FisrtHovered를 아웃라인이 나오도록 해줘야함.
        XRBaseInteractor interactor = args.interactorObject as XRBaseInteractor;

        if (interactor.interactablesHovered.Count > 0)
        {
            var firstHovered = interactor.interactablesHovered[0];  // Exit 시에 다시 0 번에 호버가 있으면 그 호버의 outline을 켜준다. 
            CustomKnob obj = firstHovered as CustomKnob;
            if (obj != null)
            {
                obj.ExitUpdateOutLine(args.interactorObject as IXRSelectInteractor);
            }
        }

    }

    protected override void OnSelectEntering(SelectEnterEventArgs args)
    {
        // 여기는 Base 보다 앞에 나와줘야함. 
        // 그런데 InterActor obj 는 왜 아무런 문제가 없지? 뒤에 나와도?
        myOutline.enabled = true;
        base.OnSelectEntering(args);

    }

    protected override void OnSelectExiting(SelectExitEventArgs args)
    {
        base.OnSelectExiting(args);
        myOutline.enabled = false;
    }

    private void UpdateOutLine(IXRSelectInteractor interactor, IXRHoverInteractable firstHoverd)
    {
        Debug.Log($"{firstHoverd.transform.gameObject.name}");
        Debug.Log($"{IsSelectableBy(interactor)} -> t /f ?");

        // 아 여기서 UpdateOutLine을 Exit에서 부르게 되면 this가 이전 Exit 되는 오브젝트 이기 때문에 문제가 생기는거임

        if (IsSelectableBy(interactor) && object.ReferenceEquals(firstHoverd, this))
        {
            if (!isSelected)
            {
                myOutline.enabled = true;
            }
        }
    }
    public void ExitUpdateOutLine(IXRSelectInteractor interactor)
    {
        if (IsSelectableBy(interactor))
        {
            if (!isSelected)
            {
                myOutline.enabled = true;
            }
        }
    }

    public float GetDistanceThreshold()
    {
        return grabDistanceThreshold;

    }

    public float GetInteractDistance()
    {
        return grabDistance;

    }

    public Transform GetTransform()
    {
        return transform;
    }

    public bool GetSingleGrab()
    {
        return isSingleGrab;

    }
}
