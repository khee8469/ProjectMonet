using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JJH;
using Jc;

namespace JJH
{
    public class BlockCollider : MonoBehaviour
    {
        [Tooltip("콜라이더 on off -> id 매칭 ")]
        [SerializeField] private int colID;

        // 로비에 있는 col 에서 true 라면 col을 해제해준다. 

        [Tooltip("자신의 콜라이더")]
        [SerializeField] private Collider col;

        private void Awake()
        {
            col = GetComponent<Collider>(); 
        }
        private void Start()
        {
            for(int i=0; i < Manager.PlayableData.CanvasData.colStatus.Length; i++)
            {
                if (Manager.PlayableData.CanvasData.colStatus[colID]==true)
                {
                    col.enabled = false;
                }
            }
        }

    }
}

