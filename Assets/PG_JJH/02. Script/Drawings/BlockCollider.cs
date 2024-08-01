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
        [SerializeField] private int colID; // 0 1 2 id 번호로 ->  1 2 3 스테이지 

        // 로비에 있는 col 에서 true 라면 col을 해제해준다. 

        [Tooltip("자신의 콜라이더")]
        [SerializeField] private Collider col;

        [Header("할당된 퀘스트 아이디")]
        [Tooltip("퀘스트 아이디 ->해당 챕터 그리기 해금 ")]
        [SerializeField] private int questID;

        private void Awake()
        {
            col = GetComponent<Collider>(); 
        }

        private void Start()
        {
            /*for(int i=0; i < Manager.PlayableData.CanvasData.colStatus.Length; i++)
            {
                if (Manager.PlayableData.CanvasData.colStatus[colID]==true)
                {
                    col.enabled = false;
                }
            }*/

            // 인스펙터 창에서 col 오브젝트마다 자신에게 해당되는 questID 할당해주기. 
            // proceed 또는 complete 상태면 collider 열어주기









        }


    }
}

