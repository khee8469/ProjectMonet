using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Jc
{
    // 게임 엔딩 NPC
    public class EndingNPC : NPC
    {
        [SerializeField]
        private Collider[] cols;

        [SerializeField]
        private CinemachineVirtualCamera endingVC;

        [SerializeField]
        private CinematicBilboardUI bilboardUI;

        private Coroutine endingRoutine;

        IEnumerator EndingRoutine()
        {
            for(int i=0; i<cols.Length; i++)
            {
                cols[i].enabled = false;
            }
            Manager.Camera.SetPriority(endingVC, (int)CinemachineBlendDefinition.Style.EaseInOut, 4f);
            yield return Manager.UI.FadeInRoutine(2.0f, endingVC.transform);
            yield return Manager.UI.FadeOutRoutine(2.0f, endingVC.transform);

            builboardUI.EnableBuilboard = false;
            dialogText.enabled = true;
            textBackImage.enabled = true;
            builboardUI.transform.localPosition = new Vector3(0, 1.4f, 0.3f);

            for (int i =0; i<currentQuest.clearNarrations.Count; i++)
            {
                floatingAnim.Play("OnFloating");
                dialogText.text = currentQuest.clearNarrations[curQuestDialogIndex++].text;
                yield return new WaitForSeconds(2.0f);
            }

            Manager.Sound.StopBGM();
            Manager.Scene.LoadScene("Ending");
        }

        protected override void OnTriggerEnter(Collider other)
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

                quest.ChangeState(QuestState.Complete);
                currentQuest = quest;

                // 아이템 사용 성공
                Manager.Item.UseSuccessItem(quest.QuestData.needItemID);
                Destroy(other.gameObject);
                endingRoutine = StartCoroutine(EndingRoutine());
            }
        }
    }
}
