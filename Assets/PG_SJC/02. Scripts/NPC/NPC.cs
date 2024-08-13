using JJH;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Jc
{
    public class NPC : MonoBehaviour
    {
        [Header("에디터 세팅")]
        [SerializeField]
        protected int id;
        public int ID { get { return id; } }

        [SerializeField]
        protected NPCData npcData;
        public NPCData NPCData { get { return npcData; } }

        [SerializeField]
        protected List<int> questIDList = new List<int>();
        public List<int> QuestIDList { get { return questIDList; } }

        [SerializeField]
        protected List<int> narrationChangeQuestIDs = new List<int>();  // 기본 나레이션 변경 퀘스트 ID

        [SerializeField]
        protected List<int> basicNarrations = new List<int>();       // 기본 나레이션 ID
        public List<int> BasicNarrations { get { return basicNarrations; } }

        [SerializeField]
        protected TextMeshProUGUI dialogText;     // 다이얼로그 텍스트
        [SerializeField]
        protected Image textBackImage;            // 다이얼로그 텍스트 백 이미지
        [SerializeField]
        protected BilboardUI builboardUI;        // 빌보드 UI

        [SerializeField]
        protected Animator npcHoverAnim;    // NPC 호버링 애니메이션

        [SerializeField]
        protected Animator floatingAnim;      // 다이얼로그 텍스트 플로팅 애니메이터

        [Space(5)]
        [Header("밸런싱")]
        [Space(5)]
        [SerializeField]
        protected bool isInteracted = true;    // 상호작용 여부
        public bool IsInteracted { get { return isInteracted; } }

        [SerializeField]
        protected Quest currentQuest;

        [SerializeField]
        protected int basicNarrationIndex = 0;     // 기본 나레이션 인덱스

        [SerializeField]
        protected int curQuestDialogIndex = 0;     // 퀘스트 대화 진행 인덱스
        [SerializeField]
        protected int curBasicDialogIndex = 0;     // 기본 대화 진행 인덱스 

        private Coroutine removeTextRoutine;
        private Coroutine removeImageRoutine;
        private Coroutine disableBuilboardRoutine;

        [Header("사운드")]
        [Tooltip("퀘스트 수주 사운드")]
        [SerializeField]
        protected int systemSound_8 = 5100008;
        [Tooltip("퀘스트 완료 사운드")]
        [SerializeField]
        protected int systemSound_9 = 5100009;


        protected virtual void Start()
        {
            LoadData();

            for (int i = 0; i < narrationChangeQuestIDs.Count; i++)
            {
                Manager.Quest.QuestDic[narrationChangeQuestIDs[i]].OnClearQuest += BasicNarrationSetting;
            }
            StartCoroutine(Extension.ActionDelay(1.5f, () => BasicNarrationInitSetting()));
        }

        /// <summary>
        /// NPC 데이터 로드
        /// </summary>
        private void LoadData()
        {
            // NPC 데이터 할당
            if (!Manager.Data.NPCDataDic.ContainsKey(id))
            {
                Debug.Log($"{id}에 해당하는 NPC 데이터가 존재하지 않습니다.");
                return;
            }

            npcData = Manager.Data.NPCDataDic[id];

            // 데이터에 따른 퀘스트 할당
            questIDList = npcData.questIDList;

            // 기본 나레이션 리스트 할당
            if (npcData.narrationBundleID == null || npcData.narrationBundleID.Count < 1
                || !Manager.Data.NarrationBundleDic.ContainsKey(npcData.narrationBundleID[basicNarrationIndex])
                || Manager.Data.NarrationBundleDic[npcData.narrationBundleID[basicNarrationIndex]].Count < 1)
            {
                Debug.Log($"{id}NPC의 {basicNarrationIndex}번째 기본 대사가 존재하지 않습니다.");
                return;
            }
            basicNarrations = Manager.Data.NarrationBundleDic[npcData.narrationBundleID[basicNarrationIndex]];
        }


        // 기본 나레이션 초기 세팅
        public void BasicNarrationInitSetting()
        {
            for (int i = 0; i < narrationChangeQuestIDs.Count; i++)
            {
                int id = narrationChangeQuestIDs[i];
                if (!Manager.Quest.QuestDic.ContainsKey(id))
                {
                    Debug.Log($" NPC{npcData.npcName} BasicNarrationSetting Error : {id}에 해당하는 퀘스트가 존재하지 않습니다.");
                    break;
                }
                else if (Manager.Quest.QuestDic[id].State == QuestState.Complete)
                {
                    basicNarrationIndex = i + 1;
                }

                if (!Manager.Data.NarrationBundleDic.ContainsKey(npcData.narrationBundleID[basicNarrationIndex])
                    || Manager.Data.NarrationBundleDic[npcData.narrationBundleID[basicNarrationIndex]].Count < 1)
                {
                    Debug.Log($"{id}NPC의 {basicNarrationIndex}번째 기본 대사가 존재하지 않습니다.");
                    return;
                }
                basicNarrations = Manager.Data.NarrationBundleDic[npcData.narrationBundleID[basicNarrationIndex]];

            }
        }
        // 퍼즐/퀘스트를 통한 기본 나레이션 변경
        public void BasicNarrationSetting(Quest quest)
        {
            for (int i = 0; i < narrationChangeQuestIDs.Count; i++)
            {
                if (narrationChangeQuestIDs[i] == quest.QuestID)
                {
                    basicNarrationIndex = i + 1;
                    break;
                }
            }

            if (!Manager.Data.NarrationBundleDic.ContainsKey(npcData.narrationBundleID[basicNarrationIndex])
                || Manager.Data.NarrationBundleDic[npcData.narrationBundleID[basicNarrationIndex]].Count < 1)
            {
                Debug.Log($"{id}NPC의 {basicNarrationIndex}번째 기본 대사가 존재하지 않습니다.");
                return;
            }
            basicNarrations = Manager.Data.NarrationBundleDic[npcData.narrationBundleID[basicNarrationIndex]];
        }
        public void HoverEnterNPC()
        {
            npcHoverAnim.SetBool(Manager.Param.OnFloating, true);
        }
        public void HoverExitNPC()
        {
            npcHoverAnim.SetBool(Manager.Param.OnFloating, false);
        }

        // 상호작용 시 
        public virtual bool OnInteract(PlayerQuestController questController)
        {
            // 최초 상호작용 처리
            // 현재 진행할 퀘스트 할당
            currentQuest = GetQuest();

            // 진행할 퀘스트가 없다면 기본 대사, 특수 대사 출력
            UpdateDialog(questController);
            return true;
        }
        // 상호작용 도중 이탈 시
        public virtual void OnExitInteract()
        {
            dialogText.enabled = false;
            textBackImage.enabled = false;
            // 다이얼로그 인덱스 수정
            curQuestDialogIndex = 0;
            curBasicDialogIndex = 0;
        }

        // 활성화되어있는 퀘스트 반환
        protected Quest GetQuest()
        {
            foreach (int questID in questIDList)
            {
                Quest quest = Manager.Quest.GetQuest(questID);

                // 이미 완료된 퀘스트, 비활성화 퀘스트 continue
                if (quest.State == QuestState.Complete || quest.State == QuestState.DisActive)
                    continue;

                // 활성화 또는 진행중 퀘스트일 경우 && 수락NPC와 완료NPC가 다른 경우
                // 수주 NPC만 상호작용이 가능
                if ((quest.State == QuestState.Active || quest.State == QuestState.Proceed)
                    && (quest.QuestData.acceptNPCID != quest.QuestData.clearNPCID)
                    && (ID != quest.QuestData.acceptNPCID))
                {
                    if (quest.State == QuestState.Proceed && quest.QuestData.proceedType == QuestProccedType.Item)
                        return quest;
                    continue;
                }
                
                return quest;
            }

            return null;
        }

        protected virtual void UpdateDialog(PlayerQuestController questController = null)
        {
            if (removeTextRoutine != null)
            {
                StopCoroutine(removeTextRoutine);
                removeTextRoutine = null;
            }

            if (disableBuilboardRoutine != null)
            {
                StopCoroutine(disableBuilboardRoutine);
                disableBuilboardRoutine = null;
            }


            builboardUI.EnableBuilboard = true;
            dialogText.enabled = true;
            textBackImage.enabled = true;
            // 현재 할당된 퀘스트가 없는 경우
            if (currentQuest == null)
            {
                // 플로팅 애니메이션
                floatingAnim.Play("OnFloating");

                if (curBasicDialogIndex >= basicNarrations.Count)
                {
                    curBasicDialogIndex = 0;
                }

                dialogText.text = Manager.Data.NarrationDataDic[basicNarrations[curBasicDialogIndex++]].text;
                return;
            }

            // 할당된 퀘스트가 있는 경우
            // 퀘스트 상태에 따른 대화 출력
            switch (currentQuest.State)
            {
                // 퀘스트 수주
                case QuestState.Active:
                    // 대화 종료 체크
                    if (curQuestDialogIndex >= currentQuest.receiveNarrations.Count - 1)
                    {
                        // 플로팅 애니메이션
                        floatingAnim.Play("OnFloating");
                        // 대화 진행
                        dialogText.text = currentQuest.receiveNarrations[curQuestDialogIndex++].text;

                        removeTextRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => dialogText.enabled = false));
                        removeImageRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => textBackImage.enabled = false));
                        disableBuilboardRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => builboardUI.EnableBuilboard = false));
                        // 최초 등록 (수주 시에만 최초로 등록)
                        // 플레이어에 퀘스트 등록
                        questController?.ReceiveQuest(currentQuest);
                        // 퀘스트 진행중 상태로 변경
                        currentQuest.ChangeState(QuestState.Proceed);
                        curQuestDialogIndex = 0;

                        //사운드
                        Manager.Sound.PlaySFX(systemSound_8);
                        return;
                    }
                    // 플로팅 애니메이션
                    floatingAnim.Play("OnFloating");
                    // 대화 진행
                    dialogText.text = currentQuest.receiveNarrations[curQuestDialogIndex++].text;
                    break;
                // 퀘스트 진행중
                case QuestState.Proceed:
                    // 아이템 전달형 퀘스트
                    // 완료 NPC와 아이템 전달이 아닌 대화를 시작한 경우
                    if(currentQuest.QuestData.proceedType == QuestProccedType.Item
                        && currentQuest.QuestData.clearNPCID != currentQuest.QuestData.acceptNPCID
                        && ID == currentQuest.QuestData.clearNPCID)
                    {
                        // 플로팅 애니메이션
                        floatingAnim.Play("OnFloating");

                        if (curBasicDialogIndex >= basicNarrations.Count)
                        {
                            curBasicDialogIndex = 0;
                        }

                        dialogText.text = Manager.Data.NarrationDataDic[basicNarrations[curBasicDialogIndex++]].text;
                        //removeTextRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => dialogText.enabled = false));
                        //removeImageRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => textBackImage.enabled = false));
                        return;
                    }

                    // 플로팅 애니메이션
                    floatingAnim.Play("OnFloating");
                    dialogText.text = currentQuest.receiveNarrations[currentQuest.receiveNarrations.Count - 1].text;
                    //removeTextRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => dialogText.enabled = false));
                    //removeImageRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => textBackImage.enabled = false));
                    //disableBuilboardRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => builboardUI.EnableBuilboard = false));
                    break;
                // 퀘스트 완료
                case QuestState.Clear:
                    // 수주 NPC와 완료 NPC가 다른 경우 
                    // 수주 NPC의 마지막 대사 진행
                    if (currentQuest.QuestData.clearNPCID != id)
                    {
                        Debug.Log("마지막 대사 출력");
                        // 대화 진행
                        // 플로팅 애니메이션
                        floatingAnim.Play("OnFloating");
                        dialogText.text = currentQuest.receiveNarrations[currentQuest.receiveNarrations.Count - 1].text;

                        //removeTextRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => dialogText.enabled = false));
                        //removeImageRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => textBackImage.enabled = false));
                        //disableBuilboardRoutine = StartCoroutine(Extension.ActionDelay(2.0f, () => builboardUI.EnableBuilboard = false));
                        return;
                    }

                    // 대화 종료 처리
                    if(curQuestDialogIndex >= currentQuest.clearNarrations.Count)
                    {
                        builboardUI.EnableBuilboard = false;
                        dialogText.enabled = false;
                        textBackImage.enabled = false;

                        // 퀘스트 완료 상태로 변경
                        currentQuest.ChangeState(QuestState.Complete);

                        // NPC 상태 변경
                        curQuestDialogIndex = 0;

                        if(currentQuest.QuestData.rewardItemID != -1)
                        {
                            //보상아이템이있으면 토스트 텍스트 출력
                            string itemName = Manager.Item.ItemDataDic[currentQuest.QuestData.rewardItemID].itemName;
                            Manager.UI.OpenToast(itemName);
                        }

                        //사운드
                        Manager.Sound.PlaySFX(systemSound_9);
                        return;
                    }

                    // 마지막 대화 체크
                    if (curQuestDialogIndex == currentQuest.clearNarrations.Count - 1)
                    {
                        // 대화 진행
                        // 플로팅 애니메이션
                        floatingAnim.Play("OnFloating");
                        dialogText.text = currentQuest.clearNarrations[curQuestDialogIndex++].text;
                        return;
                    }

                    // 대화 진행
                    // 플로팅 애니메이션
                    floatingAnim.Play("OnFloating");
                    dialogText.text = currentQuest.clearNarrations[curQuestDialogIndex++].text;

                    break;
                default:
                    break;
            }
        }
        protected virtual void OnTriggerEnter(Collider other)
        {
            // 아이템과 트리거된 경우
            if (Manager.Layer.itemLM.Contain(other.gameObject.layer))
            {
                Quest quest = GetQuest();
                if (quest == null)
                    return;
                if (quest.State != QuestState.Proceed)
                    return;      // 퀘스트가 진행중이 아닐경우
                if (quest.QuestData.needItemID == -1)
                    return;       // 퀘스트가 아이템 수령방식이 아닐경우
                if (quest.QuestData.clearNPCID != this.id)
                    return;  // 퀘스트의 수령 NPC가 현재 NPC가 아닐경우

                quest.ChangeState(QuestState.Clear);
                currentQuest = quest;
                UpdateDialog();

                // 아이템 사용 성공
                Manager.Item.UseSuccessItem(quest.QuestData.needItemID);
                Destroy(other.gameObject);
            }
        }
    }
}

