using EPOOutline;
using Jc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Content.Interaction;
using UnityEngine.XR.Interaction.Toolkit;

public enum  ButtonType
{
    None = -1,
    OnlyPress,
    PressAndRelease
    
}


[RequireComponent(typeof(Outlinable))]
public class CustomButton : XRPushButton
{
    // 버튼의 종류에 따라 
    // 1. 누르기만 하면 작동
    // 2. 누르고 떼야 작동
    // 3. 누르고 있어야 쟉동 ? 

    [Space(5)]
    [Header("------ 커스텀 컴포넌트 ------")]
    [Space(5)]
    [Header("버튼의 타입")]
    [SerializeField]
    protected ButtonType buttonType;

    public ButtonType ButtonType { get { return buttonType; } }

    // 여기서 아웃라인 적용 시켜주기 

    /*[Tooltip("적용 시켜 줄 아웃라인 -> 자동할당 ")]
    [SerializeField]
    public Outlinable myOutline;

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


    protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
    }

    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);
    }

    public float GetDistanceThreshold()
    {
        throw new System.NotImplementedException();
    }

    public float GetInteractDistance()
    {
        throw new System.NotImplementedException();
    }

    public Transform GetTransform()
    {
        throw new System.NotImplementedException();
    }

    public bool GetSingleGrab()
    {
        throw new System.NotImplementedException();
    }*/


    /*protected override void OnHoverEntered(HoverEnterEventArgs args)
    {
        base.OnHoverEntered(args);
        XRBaseInteractor interactor = args.interactorObject as XRBaseInteractor;
        Debug.Log(interactor.interactablesHovered.Count);
        var lastHovered = interactor.interactablesHovered[interactor.interactablesHovered.Count - 1];
        var firstHovered = interactor.interactablesHovered[0];
        UpdateOutLine(args.interactorObject as IXRSelectInteractor, firstHovered);
    }




    protected override void OnHoverExited(HoverExitEventArgs args)
    {
        base.OnHoverExited(args);

        // Exit으로 하는 경우랑... 만약에 자신이 더 이상 IsSelecteableBy를 true로 받지 못하는 경우에 아웃라인을 꺼줘야하는데 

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
            InteractObject obj = firstHovered as InteractObject;
            if (obj != null)
            {
                obj.ExitUpdateOutLine(args.interactorObject as IXRSelectInteractor);
            }
        }
    }


    protected override void OnSelectEntered(SelectEnterEventArgs args)
    {
        base.OnSelectEntered(args);
        myOutline.enabled = true;

    }

    protected override void OnSelectExited(SelectExitEventArgs args)
    {
        base.OnSelectExited(args);
        myOutline.enabled = false;
    }

    private void UpdateOutLine(IXRSelectInteractor interactor, IXRHoverInteractable firstHoverd)
    {
        // 아 여기서 UpdateOutLine을 Exit에서 부르게 되면 this가 이전 Exit 되는 오브젝트 이기 때문에 문제가 생기는거임
        if (IsSelectableBy(interactor) && object.ReferenceEquals(firstHoverd, this))
        {
            myOutline.enabled = true;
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
*/








}


