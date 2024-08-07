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
            // 퀘스트 ID가 없으면 RETURN 
            if(!Manager.Quest.QuestDic.ContainsKey(questID))
            {
                Debug.Log("퀘스트 아이디가 없습니다.");
                return;
            }

            // 진행중 이거나 clear 전일 때 까지 col 해제
            // complete 시 다시 콜라이더 켜줘서 다시 안그려도 되도록? 
            if (Manager.Quest.QuestDic[questID].State == QuestState.Clear ||
                Manager.Quest.QuestDic[questID].State == QuestState.Proceed ||
                Manager.Quest.QuestDic[questID].State == QuestState.Complete)
            {
                col.enabled = false;
            }
        }


    }
}

