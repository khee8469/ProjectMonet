using System.Collections;
using System.Collections.Generic;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Jc
{
    public class UIManager : Singleton<UIManager>
    {
        [Header("유저 메인 캔버스")]
        [SerializeField]
        private Canvas mainCanavas;

        [Header("페이드 이미지")]
        [SerializeField]
        private Image fadeImage;

        [Header("팝업 그룹 (인벤토리/퀘스트)")]
        [SerializeField]
        private GameObject infoGruop;

        [Header("퀘스트 엔트리 프리팹")]
        [SerializeField]
        private QuestEntry questEntryPrefab;
        public QuestEntry QuestEntryPrefab { get { return questEntryPrefab; } }

        // 퀘스트 엔트리 딕셔너리
        private Dictionary<int, QuestEntry> questEntryDic = new Dictionary<int, QuestEntry>();

        [Header("퀘스트 엔트리 그룹 트랜스폼")]
        [SerializeField]
        private RectTransform questEntryTr;

        private bool onPopup = false;
        public bool OnPopup 
        {
            get { return onPopup; } 
            private set 
            { 
                onPopup = value;
                OnPopUpChange?.Invoke();
            }
        }

        public UnityAction OnPopUpChange; 

        private void Start()
        {
            infoGruop.SetActive(false);
        }

        // 카메라 앞에 고정하는게 아닌 월드에 고정 하는 방식으로 변경 해보기 

        public void CameraInit()
        {
            Camera renderCamera = Camera.main;
            Debug.Log(renderCamera);
            if (renderCamera == null) return;

            mainCanavas.worldCamera = renderCamera;
        }

        // 페이드 인
        public IEnumerator FadeInRoutine(float fadeTime = 0f)
        {
            float rate = 0f;
            Color fadeInColor = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 1f);
            Color fadeOutColor = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 0f);
            
            while (rate < 1f)
            {
                rate += Time.deltaTime / fadeTime;
                fadeImage.color = Color.Lerp(fadeOutColor, fadeInColor, rate);
                yield return null;
            }
        }
        // 페이드 아웃
        public IEnumerator FadeOutRoutine(float fadeTime = 0f)
        {
            float rate = 0f;
            Color fadeInColor = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 1f);
            Color fadeOutColor = new Color(fadeImage.color.r, fadeImage.color.g, fadeImage.color.b, 0f);

            while (rate < 1f)
            {
                rate += Time.deltaTime / fadeTime;
                fadeImage.color = Color.Lerp(fadeInColor, fadeOutColor, rate);
                yield return null;
            }
        }

        public Transform playerTr;
        public void transformInit()
        {
            // 다른 오브젝트에서 이 오브젝트의 변수에 접근해서 그 변수에 자신의 transform 을 할당시킴. 
            // 카메라의 자식이 아닌 월드 고정 or 스냅턴에 고정되도록 camera의 Transform
            // 이 아닌 몸통의 transform 으로 변경해보기 
            
        }

        // 인벤토리/퀘스트 창 열기
        public void OpenInfoGroup()
        {
            infoGruop.transform.parent = Camera.main.transform;
            infoGruop.transform.localPosition = Vector3.zero;
            infoGruop.transform.localRotation = Quaternion.identity;
            /*if (playerTr!=null)
            {
                infoGruop.transform.parent = playerTr;
                infoGruop.transform.localPosition = Vector3.zero;
                infoGruop.transform.localRotation = Quaternion.identity;
            }*/

            infoGruop.SetActive(true);

            OnPopup = true;
        }
        // 인벤토리/퀘스트 창 닫기
        public void CloseInfoGroup()
        {
            //Manager.PlableData.SaveSlotData();
            infoGruop.transform.parent = this.transform; // 부모 해제 인듯 . 
            infoGruop.SetActive(false);
            OnPopup = false;
        }

        public void CreateEntry(Quest quest)
        {
            if (questEntryDic.ContainsKey(quest.QuestID))
                return;

            // 퀘스트 엔트리 생성
            QuestEntry entry = Instantiate(questEntryPrefab, questEntryTr);
            entry.OwnerQuest = quest;
            entry.entryID = quest.QuestID;
            entry.InitSetting();

            questEntryDic.Add(quest.QuestID, entry);
        }
        public void RemoveEntry(Quest quest)
        {
            if (!questEntryDic.ContainsKey(quest.QuestID))
                return;

            Destroy(questEntryDic[quest.QuestID]);
            questEntryDic.Remove(quest.QuestID);
        }
    }
}