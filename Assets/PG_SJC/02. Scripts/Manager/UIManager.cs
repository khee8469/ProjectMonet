using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.XR.CoreUtils;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

namespace Jc
{
    public class UIManager : Singleton<UIManager>
    {
        [Header("유저 메인 캔버스")]
        [SerializeField]
        private Canvas mainCanvas;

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


        [Header("팝업 그룹 (아이템 획득)")]
        [SerializeField]
        private GameObject toastPopUp;
        [Header("버튼 애니 텍스트 프리펩")]
        [SerializeField]
        private GameObject textButtonPrefab;
        [Header("이젤 애니 텍스트 프리펩")]
        [SerializeField]
        private GameObject textEaselPrefab;
        [Header("아이템 획득 텍스트 부모")]
        [SerializeField]
        public RectTransform notificationsPanel;

        [Header("ui 사운드")]
        [Tooltip("인벤토리 창 on 사운드")]
        [SerializeField] private int systemSound_1 = 5100001;
        [Tooltip("토스트 텍스트 사운드")]
        [SerializeField] private int systemSound_7 = 5100007;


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
            toastPopUp.SetActive(false);
        }

        private void OnDisable()
        {
            //신 전환하면 ui매니저로 다시 돌아가기
            CloseToast();
        }

        // 카메라 앞에 고정하는게 아닌 월드에 고정 하는 방식으로 변경 해보기 

        public void CameraInit()
        {
            Camera renderCamera = Camera.main;
            Debug.Log(renderCamera);
            if (renderCamera == null) return;

            //mainCanvas.worldCamera = renderCamera;
        }

        // 페이드 인
        public IEnumerator FadeInRoutine(float fadeTime = 0f, Transform cameraTr = null)
        {
            Transform targetTransform = cameraTr == null ? Camera.main.transform : cameraTr;
            mainCanvas.transform.position = targetTransform.position + targetTransform.forward * 0.1f;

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
        public IEnumerator FadeOutRoutine(float fadeTime = 0f, Transform cameraTr = null)
        {
            Transform targetTransform = cameraTr == null ? Camera.main.transform : cameraTr;
            mainCanvas.transform.position = targetTransform.position + targetTransform.forward * 0.1f;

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
        
        // 인벤토리/퀘스트 창 열기
        public void OpenInfoGroup()
        {
            /*infoGruop.transform.parent = Camera.main.transform;
            infoGruop.transform.localPosition = Vector3.zero;
            infoGruop.transform.localRotation = Quaternion.identity;*/

            // 카메라 고정이 아닌 몸통 고정 
            // ui 킬 때의 시스템 사운드 재생  
            Manager.Sound.PlaySFX(systemSound_1);

            if (playerTr != null)
            {
                infoGruop.transform.parent = playerTr;
                infoGruop.transform.localPosition = Vector3.zero;
                infoGruop.transform.localRotation = Quaternion.identity;
            }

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

        public void InitQuestEntry()
        {
            List<int> entryKeys = new List<int>();
            foreach(int key in questEntryDic.Keys)
            {
                entryKeys.Add(key);
            }
            
            foreach(int key in entryKeys)
            {
                Destroy(questEntryDic[key].gameObject);
                questEntryDic.Remove(key);
            }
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
            {
                Debug.Log($"{quest.QuestID}에 해당하는 퀘스트 엔트리가 존재하지 않습니다.");
                return;
            }

            Destroy(questEntryDic[quest.QuestID].gameObject);
            questEntryDic.Remove(quest.QuestID);
        }

        Queue toastQueue = new Queue();

        //토스트 창 실행
        public void OpenToast(string itemName)
        {
            //캔버스 위치 카메라 앞으로
            toastPopUp.transform.parent = Camera.main.transform;
            toastPopUp.transform.localPosition = new Vector3(0,-0.1f,0.4f);
            toastPopUp.transform.localRotation = Quaternion.identity;
            //활성화
            toastPopUp.SetActive(true);
            //텍스트 생성 및 입력
            AddNotification(itemName);

            //toastPopUp.transform.parent = null;

            //사운드 출력
            Manager.Sound.PlaySFX(systemSound_7);
        }
        //토스트 창 닫기
        public void CloseToast()
        {
            toastPopUp.transform.parent = this.transform;
            toastPopUp.SetActive(false);
        }

        // 새로운 알림 메시지 추가
        public void AddNotification(string itemName)
        {
            GameObject newText = new GameObject();
            if (itemName == "물감")
            {
                newText = Instantiate(textEaselPrefab, notificationsPanel);
                newText.GetComponentInChildren<TextMeshProUGUI>().text = $"\n<color=#ffe66b>[{itemName}]</color>을/를 \n<color=#FFFFFF>‘로비 이젤 하단’에</color> " +
                $"<color=#ffe66b>획득</color> <color=#FFFFFF>하였습니다</color>.\n\n <size=24>         로비의 캔버스 이젤 우측          클릭";
            }
            else
            {
                newText = Instantiate(textButtonPrefab, notificationsPanel);
                newText.GetComponentInChildren<TextMeshProUGUI>().text = $"\n<color=#ffe66b>[{itemName}]</color>을/를 \n<color=#FFFFFF>‘인벤토리’에</color> " +
                $"<color=#ffe66b>획득</color> <color=#FFFFFF>하였습니다</color>.\n\n <size=24>                      컨트롤러의          버튼 클릭";
            }

            newText.transform.localScale = Vector3.one;

            toastQueue.Enqueue(newText);
            StartCoroutine(ToastCorutine(newText));
        }

        

        IEnumerator ToastCorutine(GameObject text)
        {
            yield return new WaitForSeconds(10);
            Destroy(text.gameObject);
            toastQueue.Dequeue();
            
            //큐가 없으면 닫기
            if(toastQueue.Count == 0)
            {
                CloseToast();
            }
        }

        
        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.J))
            {
                OpenToast("테스트");
            }
            else if (Input.GetKeyDown(KeyCode.K))
            {
                OpenToast("물감");
            }
        }
    }
}