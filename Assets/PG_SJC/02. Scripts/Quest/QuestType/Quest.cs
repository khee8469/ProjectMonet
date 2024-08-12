using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Jc
{
    /// <summary>
    /// 퀘스트 최상위 클래스
    /// </summary>
    [Serializable]
    public class Quest : MonoBehaviour
    {
        [Header("에디터 세팅")]
        [Tooltip("퀘스트 ID")]
        [SerializeField]
        protected int questID;
        public int QuestID { get { return questID; } set { questID = value; } }

        [Tooltip("퀘스트 상태")]
        [SerializeField]
        protected QuestState state;
        public QuestState State 
        { 
            get 
            { 
                return state; 
            } 
            set 
            { 
                state = value;

                if (state == QuestState.Complete && questData.rewardItemID != -1)
                {
                    StartCoroutine(Extension.ActionDelay(0.5f, () => RewardItem()));
                }
            } 
        }

        [Space(10)]
        [Header("로딩 데이터")]
        [Space(5)]
        [Tooltip("퀘스트 데이터")]
        [SerializeField]
        protected QuestData questData;
        public QuestData QuestData { get { return questData; } set { questData = value; } }

        [Tooltip("퀘스트 수주 나레이션 리스트")]
        public List<NarrtionData> receiveNarrations;

        [Tooltip("퀘스트 클리어 나레이션 리스트")]
        public List<NarrtionData> clearNarrations;

        public UnityAction<QuestState> OnChangeState;

        public UnityAction<Quest> OnClearQuest;

        private void RewardItem()
        {
            // 지급할 아이템이 존재할 경우
            if (questData.rewardItemID == -1) return;

            //보상아이템이있으면 토스트 텍스트 출력
            string itemName = Manager.Item.ItemDataDic[QuestData.rewardItemID].itemName;
            Manager.UI.OpenToast(itemName);
            
            Manager.Item.GetItem(questData.rewardItemID, true);
        }

        // 퀘스트 상태변경
        public void ChangeState(QuestState state)
        {
            this.state = state;
            OnChangeState?.Invoke(state);
            switch (state)
            {
                case QuestState.DisActive:
                    DisActiveQuest();
                    break;
                case QuestState.Active:
                    ActiveQuest();
                    break;
                case QuestState.Proceed:
                    ProceedQuest();
                    break;
                case QuestState.Clear:
                    ClearQuest();
                    break;
                case QuestState.Complete:
                    CompleteQuest();
                    break;
            }

            // 퀘스트 데이터 저장
            Manager.PlayableData.SaveQuestData();
        }
        // 퀘스트 비활성화
        protected virtual void DisActiveQuest()
        {

        }
        // 다음 퀘스트 활성화
        protected virtual void ActiveNextQuest(int id)
        {
            if (id == -1) return;

            // 다음 퀘스트 탐색
            Quest nextQuest = Manager.Quest.GetQuest(id);
            if (nextQuest == null)
            {
                Debug.Log($"{questData.id} : 다음 퀘스트가 존재하지 않습니다.");
                return;
            }
            // 다음 퀘스트 활성화
            nextQuest.ChangeState(QuestState.Active);
        }
        // 퀘스트 활성화 시
        protected virtual void ActiveQuest()
        {
            Debug.Log($"퀘스트 {questID} : 가 활성화 되었습니다.");
        }
        // 퀘스트 수주 시
        protected virtual void ProceedQuest()
        {
            Debug.Log($"퀘스트 {questID} : 가 진행됩니다.");

            switch (questData.proceedType)
            {
                // 대화형 퀘스트의 경우 퀘스트 수주 시 바로 완료
                case QuestProccedType.Dialog:
                    ChangeState(QuestState.Clear);
                    break;
            }
        }
        // 퀘스트 클리어 시 (수락 대기)
        protected virtual void ClearQuest()
        {
            Debug.Log($"퀘스트 {questID} : 가 완료되었습니다.");

            // 자동 클리어 퀘스트의 경우 바로 Complete 상태로 전환 (보상 수령)
            if (questData.type == QuestType.AutoClear)
            {
                ChangeState(QuestState.Complete);
            }
        }
        // 퀘스트 완료
        protected virtual void CompleteQuest()
        {
            OnClearQuest?.Invoke(this);

            // 아이템 수령완료
            if (questData.needItemID != -1)
                Manager.Item.UseSuccessItem(questData.needItemID);

            for(int i =0; i<Manager.Quest.unLockTypeQuestID.Count; i++)
            {
                if(Manager.Quest.unLockTypeQuestID[i] == this.questID)
                {
                    if (Manager.PlayableData.CanvasData.stageUnlockStatus[i + 1])
                        continue;

                    Manager.Chapter.UnlockStage(i + 1, true);
                }
            }

            if (questData.next_id < 1)
            {
                // 연계된 퀘스트가 있다면 연계된 퀘스트 클리어
                return;
            }

            // 연결된 다음 퀘스트 활성화
            ActiveNextQuest(questData.next_id);

            // 아이템 지급
            RewardItem();
        }
        public void OnClearLinkedQuest(Quest quest)
        {
            // 링크된 퀘스트가 모두 클리어된 경우
            ChangeState(QuestState.Clear);
        }
    }
}