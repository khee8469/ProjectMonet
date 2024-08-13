using System;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace JJH
{
    // 씬 이동 용 그림에 붙을 Door Script --> DoorID 번호 저장 잘 해주고. 

    public class StageDoor : XRSimpleInteractable, IComparable<StageDoor>, IActivatable, IInteractable
    {
        [Header("Door 관리 ID")]
        [Tooltip("id에 따라 on /off 결정")]
        [SerializeField] private int doorID;

        public int DoorID { get; private set; }

        [SerializeField]
        UnLockController unLockController;  // 각 door 들이 참조할 스테이지 관리 매니저

        [Header("넘어갈 씬 이름")]
        [Tooltip("string으로 관리할 씬 이름")]
        [SerializeField] string SceneName;

        [SerializeField] private new Rigidbody rigidbody;

        [SerializeField] private float distance = 1.5f;

        [SerializeField] private bool dup = false;

        [Tooltip("문짝 오브젝트")]
        [SerializeField] private Transform door;
        
        // RigidBody 필요 / xr simple 

        private void Start()
        {
            rigidbody = GetComponent<Rigidbody>();
            rigidbody.isKinematic = true;

        }
        public void stageOn(bool boolean)
        {
            /*if(boolean==true)  // true 면 진입한 것 -> 누르지 못하도록 door 닫아버리기.
            {
                this.interactionLayers = 0;
            }
            else
            {
                this.interactionLayers = -1; 
            }*/
        }


        // 이거 부모 오브젝트로 스크립트 옮기고 그 자식에 있는 놈 참조시켜서 그 자식만 움직이게 하면 어차피 콜라이더는 그대로다.
        public void UnLockRotation()
        {
            door.localRotation = Quaternion.Euler(0, -90, 0);
        }


        protected override void OnHoverEntered(HoverEnterEventArgs args)
        {
            base.OnHoverEntered(args);
        }

        protected override void OnActivated(ActivateEventArgs args)
        {
            base.OnActivated(args);
            if (Manager.PlayableData.CanvasData.stageUnlockStatus[doorID])  // doorID가 true 라면 --> 해금되어 있는 상태 
            {
                if (dup == false)
                {
                    // 씬 로드를 한 번만 하도록 
                    Manager.Scene.LoadScene(SceneName);
                    Debug.Log("씬 로드");
                    dup = true;
                    PlayerMovement.instance.IsPlayerEnable = false;
                }
            }

        }

        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            //base.OnSelectEntered(args);
        }

        public int CompareTo(StageDoor other)
        {
            if (other == null) return 1;
            return doorID.CompareTo(other.doorID);
        }

        public void Activate() // 맵이 열려 있으면 TRUE 리턴 / 안 열려 있으면 FLASE 리턴. 
        {
            /*if (Manager.PlayableData.CanvasData.stageUnlockStatus[doorID])  // doorID가 true 라면 --> 해금되어 있는 상태 
            {
                if(dup==false)
                {
                    // 씬 로드를 한 번만 하도록 
                    Manager.Scene.LoadScene(SceneName);
                    Debug.Log("씬 로드");
                    dup = true;
                    PlayerMovement.instance.IsPlayerEnable = false;
                }               
            }*/
        }

        public float GetInteractDistance()
        {
            return 10f;
        }

        public Transform GetTransform()
        {
            return transform;
        }

        public float GetDistanceThreshold()
        {
            return distance;
        }

        public bool GetSingleGrab()
        {
            return false;
        }
    }
}


