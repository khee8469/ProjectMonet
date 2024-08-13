using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Jc
{
    public class TiciTakaNPC : NPC
    {
        [Header("티키타카 NPC 세팅")]
        [Tooltip("대화를 출력할 텍스트창")]
        [SerializeField]
        private TextMeshProUGUI secondDialogText;

        [Tooltip("대화 출력 인덱스")]
        [SerializeField]
        private int secondDialogIndex;

        [Tooltip("대화 출력 애니메이션")]
        [SerializeField]
        private Animator secondFloatingAnim;

        [Tooltip("빌보드 UI")]
        [SerializeField]
        private BilboardUI secondBuilboard;

        [SerializeField]
        private Image ticitakeBackImage;  // 티키타카하는 npc 텍스트 백그라운드

        protected override void UpdateDialog(PlayerQuestController questController)
        {
            builboardUI.EnableBuilboard = true;
            dialogText.enabled = true;
            secondDialogText.enabled = false;
            textBackImage.enabled = true;

            dialogText.text = "";
            secondDialogText.text = "";
            
            // 현재 할당된 퀘스트가 없는 경우
            if (currentQuest == null)
            {
                // 플로팅 애니메이션
                floatingAnim.Play("OnFloating");
                
                if (curBasicDialogIndex >= basicNarrations.Count)
                {
                    dialogText.enabled = false;
                    builboardUI.EnableBuilboard = false;
                    textBackImage.enabled = false;
                }
                else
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
                    if (curQuestDialogIndex >= currentQuest.receiveNarrations.Count)
                    {
                        Debug.Log(3);
                        builboardUI.EnableBuilboard = false;
                        dialogText.enabled = false;
                        textBackImage.enabled = false;
                        ticitakeBackImage.enabled = false;
                        // 최초 등록 (수주 시에만 최초로 등록)
                        // 플레이어에 퀘스트 등록
                        questController.ReceiveQuest(currentQuest);
                        // 퀘스트 진행중 상태로 변경
                        currentQuest.ChangeState(QuestState.Proceed);
                        //사운드
                        Manager.Sound.PlaySFX(systemSound_8);
                        return;
                    }
                    // 티키타카
                    // 첫 퀘스트에만
                    if (currentQuest.QuestID == 1510001 && curQuestDialogIndex == secondDialogIndex)
                    {
                        Debug.Log(4);
                        dialogText.enabled = false;
                        builboardUI.EnableBuilboard = false;
                        secondDialogText.enabled = true;
                        secondBuilboard.EnableBuilboard = true;
                        textBackImage.enabled = false;
                        ticitakeBackImage.enabled = true;
                        // 플로팅 애니메이션
                        secondFloatingAnim.Play("OnFloating");
                        secondDialogText.text = currentQuest.receiveNarrations[curQuestDialogIndex++].text;
                    }
                    // 일반 NPC
                    else
                    {
                        Debug.Log(5);
                        dialogText.enabled = true;
                        builboardUI.EnableBuilboard = true;
                        secondDialogText.enabled = false;
                        secondBuilboard.EnableBuilboard = false;
                        textBackImage.enabled = true;
                        ticitakeBackImage.enabled = false;

                        // 플로팅 애니메이션
                        floatingAnim.Play("OnFloating");
                        dialogText.text = currentQuest.receiveNarrations[curQuestDialogIndex++].text;
                    }
                    break;
                // 퀘스트 진행중
                case QuestState.Proceed:
                    // 플로팅 애니메이션
                    Debug.Log(6);
                    floatingAnim.Play("OnFloating");
                    dialogText.text = currentQuest.receiveNarrations[currentQuest.receiveNarrations.Count - 1].text;
                    break;
                // 퀘스트 완료
                case QuestState.Clear:
                    // 수주 NPC와 완료 NPC가 다른 경우 
                    // 수주 NPC의 마지막 대사 진행
                    if (currentQuest.QuestData.clearNPCID != id)
                    {
                        Debug.Log(7);
                        Debug.Log("마지막 대사 출력");
                        // 대화 진행
                        // 플로팅 애니메이션
                        floatingAnim.Play("OnFloating");
                        dialogText.text = currentQuest.receiveNarrations[currentQuest.receiveNarrations.Count - 1].text;
                        return;
                    }

                    if (curQuestDialogIndex >= currentQuest.clearNarrations.Count)
                    {
                        Debug.Log(8);
                        builboardUI.EnableBuilboard = false;
                        dialogText.enabled = false;
                        textBackImage.enabled = false;
                        // 퀘스트 완료 상태로 변경
                        currentQuest.ChangeState(QuestState.Complete);
                        // 리워드 지급은 퀘스트 자체에서 진행

                        if (currentQuest.QuestData.rewardItemID != -1)
                        {
                            //보상아이템이있으면 토스트 텍스트 출력
                            string itemName = Manager.Item.ItemDataDic[currentQuest.QuestData.rewardItemID].itemName;
                            Manager.UI.OpenToast(itemName);
                        }

                        //사운드
                        Manager.Sound.PlaySFX(systemSound_9);
                        // NPC 상태 변경
                        return;
                    }

                    // 대화 종료 체크
                    if (curQuestDialogIndex == currentQuest.clearNarrations.Count-1)
                    {
                        Debug.Log(8);
                        floatingAnim.Play("OnFloating");
                        dialogText.text = currentQuest.clearNarrations[curQuestDialogIndex++].text;
                        // 리워드 지급은 퀘스트 자체에서 진행
                        // NPC 상태 변경
                        return;
                    }
                    // 대화 진행
                    // 플로팅 애니메이션
                    Debug.Log(9);
                    floatingAnim.Play("OnFloating");
                    dialogText.text = currentQuest.clearNarrations[curQuestDialogIndex++].text;
                    break;
                default:
                    Debug.Log(10);
                    break;
            }
        }

    }
}