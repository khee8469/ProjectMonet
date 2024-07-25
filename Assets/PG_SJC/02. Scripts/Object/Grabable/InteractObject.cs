using EPOOutline;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

// 상호작용할 오브젝트의 타입
public enum GrabType
{
    None = -1,          // 단순 상호작용 오브젝트 
    Direct,
    DirectRay,
    Ray
}


namespace Jc
{
    [RequireComponent(typeof(Outlinable))]  // RequireMent로 넣은 스크립트는 이거 꺼주면 알아서 나가는 듯?
    public class InteractObject : XRGrabInteractable, IInteractable
    {
        [Space(5)]
        [Header("---- 컴포넌트 커스텀 ----")]
        [Space(5)]
        [Header("오브젝트의 그랩 타입 (상호작용)")]
        [SerializeField]
        protected GrabType grabType;
        public GrabType GrabType { get { return grabType; } }

        [Header("기본값 true : 반댓손 오브젝트를 SelectExit")]
        [SerializeField]
        protected bool isSingleGrab = true;

        [Header("양손 그랩 오브젝트인지?")]
        [SerializeField]
        protected bool isTwoHanded = false;

        protected bool isGrabbed = false;   // 오브젝트의 그랩 여부

        [SerializeField]
        protected float grabDistanceThreshold;  // 그랩 최대거리
        public float GrabDistanceThreshold { get { return grabDistanceThreshold; } }

        [SerializeField]
        protected float grabDistance;       // 그랩 시 오브젝트가 위치할 거리
        public float GrabDistance { get { return grabDistance; } }

        [SerializeField]
        protected List<XRBaseInteractor> interactors;
        public List<XRBaseInteractor> Interactors { get { return interactors; } }

        [Tooltip("적용 시켜 줄 아웃라인")]
        [SerializeField]
        private Outlinable myOutline;

        // 선택 되었을 때 아웃라인을 켜 줄 오브젝트 -> Selected
        // 항상 아웃라인을 켜 줄 오브젝트 -> Always 
        // 아웃라인을 켜주지 않을 오브젝트 -> Not 

        // 조작이 가능한 모든 오브젝트에 표시 이므로 아마 Selected로 그냥 기본값으로 쓰면 될 듯 하다.

        public enum OutlineType
        {
             Selected , Always , Not
        }

        public OutlineType outlineType; 


        protected bool CheckTwoHanded()
        {
            //return interactors
            return interactors.Count >= 2;
        }

        protected override void Awake()
        {
            base.Awake();
            myOutline = GetComponent<Outlinable>();
            myOutline.ComplexMaskingMode = ComplexMaskingMode.ObstaclesMode;
            myOutline.DrawingMode = OutlinableDrawingMode.Normal;
            myOutline.OutlineLayer = 17; // 사실 크게 의미는 없는듯.
            myOutline.RenderStyle = RenderStyle.FrontBack; // 렌더러 스타일 

            myOutline.FrontParameters.Color = Color.white;
            myOutline.BackParameters.Color = Color.white;

            if (outlineType == OutlineType.Always) 
            {
                myOutline.enabled = true;
            }
            else if(outlineType == OutlineType.Not)
            {
                myOutline.enabled = false;
            }
            else if( outlineType == OutlineType.Selected)
            {
                myOutline.enabled = false;
            }
        }


        protected override void OnHoverEntered(HoverEnterEventArgs args)
        {

            /*switch (outlineType)
            {
                case OutlineType.Always:

                    break;
                case OutlineType.Selected:

                    break;
                case OutlineType.Not:

                    break;
            }*/

            myOutline.enabled = true;

            if (coroutine!=null)
            {
                StopCoroutine(coroutine);
                coroutine = StartCoroutine(StartHoverLineRoutine());
            }
            
            base.OnHoverEntered(args);
        }

        protected override void OnHoverExited(HoverExitEventArgs args)
        {
            if(coroutine!=null)
            {
                StopCoroutine(coroutine);
            }
            myOutline.enabled = false;

            base.OnHoverExited(args);
        }



        // 상속하는 자식에서 다양화

        protected override void OnSelectEntering(SelectEnterEventArgs args)
        {
            
            base.OnSelectEntering(args);
        }
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            base.OnSelectEntered(args);

            if (isTwoHanded)
            {
                interactors.Add(args.interactableObject as XRBaseInteractor);

                if (CheckTwoHanded())
                {
                    trackPosition = true;
                }
            }
        }

        protected override void OnSelectExiting(SelectExitEventArgs args)
        {
            base.OnSelectExiting(args);
        }
        protected override void OnSelectExited(SelectExitEventArgs args)
        {
            base.OnSelectExited(args);

            if (isTwoHanded)
            {
                interactors.Remove(args.interactableObject as XRBaseInteractor);

                if (!CheckTwoHanded())
                {
                    trackPosition = false;
                }
            }
        }


        Coroutine coroutine;
        public void HoverOutLine()
        {
            
        }

        private IEnumerator StartHoverLineRoutine()
        {

            yield return new WaitForSeconds(0.5f);
        }

        #region IInteractable 인터페이스 오버라이드
        public float GetDistanceThreshold()
        {
            return grabDistanceThreshold;
        }

        public float GetInteractDistance()
        {
            return grabDistance;
        }

        public bool GetSingleGrab()
        {
            return isSingleGrab;
        }

        public Transform GetTransform()
        {
            return transform;
        }
        #endregion


    }
}
