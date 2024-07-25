using EPOOutline;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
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

        [Tooltip("Hover 시에 첫 번째 오브젝트만 Hover 하기 위한 List")]
        [SerializeField]
        private List<XRBaseInteractor> hoverList;

        public List<XRBaseInteractor> HoverList { get { return hoverList; } }

        [Tooltip("적용 시켜 줄 아웃라인 -> 자동할당 ")]
        [SerializeField]
        public Outlinable myOutline;

        [Tooltip("Grab Object의 UI 마커")]
        [SerializeField] private Image uiImage;

        [Tooltip("단 하나만을 Hovered 되게 하기 위한 List")]
        private static List<InteractObject> allHoverables = new List<InteractObject>();


        // 선택 되었을 때 아웃라인을 켜 줄 오브젝트 -> Selected
        // 항상 아웃라인을 켜 줄 오브젝트 -> Always 
        // 아웃라인을 켜주지 않을 오브젝트 -> Not 

        // 조작이 가능한 모든 오브젝트에 표시 이므로 아마 Selected로 그냥 기본값으로 쓰면 될 듯 하다.

        public enum OutlineType
        {
            Selected, Always, Not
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
            myOutline.BackParameters.Enabled = false;

            myOutline.FrontParameters.Color = Color.white;
            myOutline.BackParameters.Color = Color.white;

            // 잡히는 모든 물체가 가져야 하니까 딱히 Type이 중요치는 않을 것 같다. 
            switch (outlineType)
            {
                case OutlineType.Selected:
                    myOutline.enabled = false;

                    break;
                case OutlineType.Always:
                    myOutline.enabled = true;

                    break;
                case OutlineType.Not:
                    myOutline.enabled = false;

                    break;
            }
            allHoverables.Add(this);

        }
        protected override void OnDestroy()
        {
            base.OnDestroy();
            allHoverables.Remove(this);
        }

        public override bool IsSelectableBy(IXRSelectInteractor interactor)
        {         
            return base.IsSelectableBy(interactor);
        }


        public override bool IsHoverableBy(IXRHoverInteractor interactor)
        {

            // 레이캐스트로 하나만 Hover 되도록 도전? 
            RaycastHit hit;
            if (Physics.Raycast(interactor.transform.position, interactor.transform.forward, out hit))
            {
                if (hit.transform == transform)
                {
                    return base.IsHoverableBy(interactor);
                }
            }

            return false;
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
            /*var oldestHovered = interactor.GetOldestInteractableHovered();

            if (!isSelected && object.ReferenceEquals(oldestHovered, this))
            {
                Debug.Log("아웃라인 호버");
                myOutline.enabled = true;

                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                coroutine = StartCoroutine(StartHoverLineRoutine());
            }*/
            /*XRBaseInteractor interactor = args.interactorObject as XRBaseInteractor;
            var lastHovered = interactor.interactablesHovered[interactor.interactablesHovered.Count-1];
           
            // 처음꺼로 바꿔보기
            var firstHovered = interactor.interactablesHovered[0];

            if(!isSelected && object.ReferenceEquals(firstHovered, this)) // 라스트가 아니라 첫번째꺼를 가지고 있어야 select랑 통일성 있는거 같은데? 
            {               
                myOutline.enabled = true;

                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                coroutine = StartCoroutine(StartHoverLineRoutine());
            }

            for (int i = 1; i < interactor.interactablesHovered.Count; i++)
            {
                InteractObject obj = interactor.interactablesHovered[i] as InteractObject;
                if (obj != null)
                {
                    interactionManager.HoverExit(args.interactorObject as IXRHoverInteractor, obj as IXRHoverInteractable);
                    interactor.interactablesHovered.Remove(obj);
                }
            }*/

            XRBaseInteractor interactor = args.interactorObject as XRBaseInteractor;
            var lastHovered = interactor.interactablesHovered[interactor.interactablesHovered.Count - 1];
            var firstHovered = interactor.interactablesHovered[0];
            UpdateOutLine(args.interactorObject as IXRSelectInteractor, firstHovered);

            /*for (int i = 1; i < interactor.interactablesHovered.Count-1; i++)
            {
                InteractObject obj = interactor.interactablesHovered[i] as InteractObject;
                if (obj != null)
                {
                    interactionManager.HoverExit(args.interactorObject as IXRHoverInteractor, obj as IXRHoverInteractable);
                    interactor.interactablesHovered.Remove(obj);
                }
            }*/

            base.OnHoverEntered(args);
        }

        private void UpdateOutLine(IXRSelectInteractor interactor , IXRHoverInteractable firstHoverd)
        {
            Debug.Log($"{firstHoverd.transform.gameObject.name}");
            Debug.Log($"{IsSelectableBy(interactor)} -> t /f ?");

            // 아 여기서 UpdateOutLine을 Exit에서 부르게 되면 this가 이전 Exit 되는 오브젝트 이기 때문에 문제가 생기는거임

            if (IsSelectableBy(interactor) && object.ReferenceEquals(firstHoverd, this))
            {
                Debug.Log("dd");
                if (!isSelected)
                {
                    myOutline.enabled = true;
                    if (coroutine != null)
                    {
                        StopCoroutine(coroutine);
                    }
                    coroutine = StartCoroutine(StartHoverLineRoutine());
                }
            }
        }


        public void ExitUpdateOutLine(IXRSelectInteractor interactor)
        {
            if (IsSelectableBy(interactor))
            {
                Debug.Log("dd");
                if (!isSelected)
                {
                    myOutline.enabled = true;
                    if (coroutine != null)
                    {
                        StopCoroutine(coroutine);
                    }
                    coroutine = StartCoroutine(StartHoverLineRoutine());
                }
            }
        }
        protected override void OnHoverExited(HoverExitEventArgs args)
        {
            // Exit으로 하는 경우랑... 만약에 자신이 더 이상 IsSelecteableBy를 true로 받지 못하는 경우에 아웃라인을 꺼줘야하는데 
            if (!isSelected)
            {
                myOutline.enabled = false;
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
            }
            // 내가 Exit을 했을 때 만약 firstHover가 남아 있으면 .... 그 때 아웃라인을 update 하면서 
            // 그 해당하는 FisrtHovered를 아웃라인이 나오도록 해줘야함.
            XRBaseInteractor interactor = args.interactorObject as XRBaseInteractor;

            if(interactor.interactablesHovered.Count>0)
            {
                var firstHovered = interactor.interactablesHovered[0];  // Exit 시에 다시 0 번에 호버가 있으면 그 호버의 outline을 켜준다. 
                InteractObject obj = firstHovered as InteractObject;
                if(obj != null)
                {
                    obj.ExitUpdateOutLine(args.interactorObject as IXRSelectInteractor);
                }
            }
            base.OnHoverExited(args);
        }


        // 상속하는 자식에서 다양화

        protected override void OnSelectEntering(SelectEnterEventArgs args)
        {
            if (!isSelected)
            {
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }
                myOutline.enabled = true;
                myOutline.FrontParameters.BlurShift = 0.5f;
                myOutline.FrontParameters.DilateShift = 0.5f;
            }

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
            if (!isSelected)
            {
                if (coroutine != null)
                {
                    StopCoroutine(coroutine);
                }

                myOutline.enabled = false;
            }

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

        private IEnumerator StartHoverLineRoutine()
        {
            float duration = 1f;
            while (true)
            {
                // 핑퐁으로 자연스러운 깜빡거림 구현 
                float pingpongValue = Mathf.PingPong(Time.time / 2, duration);
                myOutline.FrontParameters.BlurShift = pingpongValue;
                myOutline.FrontParameters.DilateShift = pingpongValue;
                yield return null;
            }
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
