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

        // 퀘스트 딕셔너리에서 해당하는 id 찾아서 진행중인지 확인하고 콜라이더 on off 하기
        // proced 일 때만 콜라이더 on 

        // 다음 맵 열어주는 것도 똑같이 
        // 퀘스트 깨면 열리게 해야 된다.
        // 


        private void Start()
        {
            /*for(int i=0; i < Manager.PlayableData.CanvasData.colStatus.Length; i++)
            {
                if (Manager.PlayableData.CanvasData.colStatus[colID]==true)
                {
                    col.enabled = false;
                }
            }*/

            // proceed 또는 complete 상태면 collider 열어주기








        }


    }
}

