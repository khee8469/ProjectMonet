using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JJH;
using Jc;
using UnityEngine.XR.Interaction.Toolkit;

namespace JJH
{
    [RequireComponent(typeof(Rigidbody))]
    public class ReturnLobbyScene : XRSimpleInteractable, IActivatable ,IInteractable // 얘네는 그냥 로비씬으로 전환 시켜주는 --> 씬에 있는 그림에 붙여 줄 스크립트 
    {
        public string sceneName;

        new Rigidbody rigidbody;

        [SerializeField] private float distance = 5f;

        [SerializeField] private bool dup = false;

        private void Start()
        {
            rigidbody = GetComponent<Rigidbody>();
            rigidbody.isKinematic = true;
            
        }

        protected override void OnActivated(ActivateEventArgs args)
        {
            base.OnActivated(args);
            if (dup == false)
            {
                PlayerMovement.instance.IsPlayerEnable = false;
                Manager.Scene.LoadScene(sceneName);
                dup = true;
            }
        }

        public void Activate()
        {
            /*if(dup ==false)
            {
                PlayerMovement.instance.IsPlayerEnable = false;
                Manager.Scene.LoadScene(sceneName);
                dup = true;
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


