using JJH;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

namespace Jc
{
    public enum PuzzleState { DisActive = 0, Proceed = 1, Clear = 2 }
    public class PuzzleManager : MonoBehaviour
    {
        [Header("에디터 세팅")]
        [SerializeField]
        private bool isDebugMode = false;

        [Header("퍼즐 id")]
        [SerializeField]
        private int puzzleID = -1;
        public int PuzzleID { get { return puzzleID; }}

        [Header("퍼즐 진행상태")]
        [SerializeField]
        private PuzzleState state = PuzzleState.DisActive;
        public PuzzleState State
        {
            get { return state; }
            set
            {
                state = value;
                SavePuzzleData();
            }
        }

        [Header("연계된 퍼즐 오브젝트 (퍼즐 상태를 업데이트하는 오브젝트)")]
        public List<IPuzzleable> puzzleObjects = new List<IPuzzleable>();

        [Header("퍼즐 클리어 조건 체크")]
        [SerializeField]
        private bool[] conditions;

        [Header("퍼즐 클리어 액션")]
        public UnityEvent OnClear;

        [Header("활성화 퀘스트 ID")]
        public int activeQuestID = -1;

        [Header("클리어 시 활성화 퍼즐 매니저")]
        public PuzzleManager nextPuzzleManager;

        [Header("클리어 퀘스트 ID")]
        public int clearQuestID = -1;

        [Header("퍼즐 클리어 시 지급 아이템 ID 리스트")]
        public List<int> rewardItemIDList = new List<int>(); 

        [Header("퍼즐 클리어 시 사용완료 아이템 ID 리스트")]
        public List<int> successItemIDList = new List<int>();

        [Header("초기 세팅 완료 확인")]
        public bool initSetting;

        [Tooltip("사운드")]
        [SerializeField]
        int soundID = 5200041;

        [Tooltip("클리어 파티클")]
        [SerializeField]
        GameObject clearParticle;

        [Space(5)]
        [Header("밸런싱")]
        [SerializeField]
        private bool isClear = false;

        private void OnEnable()
        {
            // 로드된 퍼즐 상태를 기반으로 퍼즐 최초세팅 진행
            StartCoroutine(Extension.ActionDelay(0.1f, ()=> InitPuzzleSetting()));

            if (!Manager.Quest.QuestDic.ContainsKey(activeQuestID))
            {
                Debug.Log($"(Puzzle : {this} / QuestID : {activeQuestID}) : 할당된 퀘스트가 없습니다.");
                return;
            }

            Quest activeQuest = Manager.Quest.QuestDic[activeQuestID];

            // 퀘스트 활성화와 동시에 퍼즐도 활성화
            if (activeQuest.State != QuestState.Complete)
                activeQuest.OnChangeState += PuzzleSetting;
        }

        // 로드된 데이터를 기반으로 퍼즐 최초세팅
        protected virtual void InitPuzzleSetting()
        {
            // 테스트모드
            if(isDebugMode)
            {
                foreach (IPuzzleable ob in puzzleObjects)
                    ob.ActiveSetting();

                this.state = PuzzleState.Proceed;
                initSetting = true;
                return;
            }

            // 속한 퍼즐 오브젝트가 존재하지 않는다면 리턴
            if (puzzleObjects == null || puzzleObjects.Count < 1)
            {
                Debug.Log($"{puzzleID} 퍼즐 매니저에 속한 퍼즐 오브젝트가 존재하지 않습니다.");
                initSetting = true;
                return;
            }

            if(!Manager.PlayableData.puzzleDataDic.ContainsKey(puzzleID))
            {
                Debug.Log($"{puzzleID} 퍼즐의 로드된 데이터가 존재하지 않습니다.");

                // 로드된 정보가 없을 경우 기본 세팅으로 할당
                foreach (IPuzzleable ob in puzzleObjects)
                    ob.DisActiveSetting();

                this.state = PuzzleState.DisActive;
                initSetting = true;
                return;
            }
            
            // 로드된 데이터는 프로퍼티를 사용하여 다시 저장하지 않음.
            // State -> this.state
            switch (Manager.PlayableData.puzzleDataDic[puzzleID])
            {
                case PuzzleState.DisActive:
                    foreach (IPuzzleable ob in puzzleObjects)
                        ob.DisActiveSetting();
                    
                    this.state = PuzzleState.DisActive;
                    break;
                case PuzzleState.Proceed:
                    foreach (IPuzzleable ob in puzzleObjects)
                        ob.ActiveSetting();

                    this.state = PuzzleState.Proceed;
                    break;
                case PuzzleState.Clear:
                    foreach (IPuzzleable ob in puzzleObjects)
                        ob.CompleteSetting();

                    this.state = PuzzleState.Clear;
                    break;
            }

            initSetting = true;
        }

        // 퍼즐 세팅 (퀘스트 객체에서 호출)
        // 퀘스트의 상태 변화에 따른 퍼즐의 비활성화/활성화
        public virtual void PuzzleSetting(QuestState state)
        {
            switch (state)
            {
                case QuestState.DisActive:
                case QuestState.Active:
                    // 퍼즐 비활성화
                    foreach (IPuzzleable ob in puzzleObjects)
                        ob.DisActiveSetting();    // 모든 퍼즐 오브젝트 비활성화

                    State = PuzzleState.DisActive;
                    break;
                case QuestState.Proceed:
                    // 퍼즐 활성화
                    foreach (IPuzzleable ob in puzzleObjects)
                        ob.ActiveSetting();    // 모든 퍼즐 오브젝트 활성화

                    State = PuzzleState.Proceed;
                    break;
                default:
                    break;
            }
        }

        public virtual void ChangeState(PuzzleState state)
        {
            if (this.state == state) 
                return;

            switch(state)
            {
                case PuzzleState.DisActive:
                    foreach (IPuzzleable ob in puzzleObjects)
                        ob.DisActiveSetting();
                    break;
                case PuzzleState.Proceed:
                    foreach (IPuzzleable ob in puzzleObjects)
                        ob.ActiveSetting();
                    break;
                case PuzzleState.Clear:
                    foreach (IPuzzleable ob in puzzleObjects)
                        ob.CompleteSetting();
                    break;
            }
            State = state;
        }

        // 퍼즐 데이터 로드
        // 퍼즐 데이터 세이브
        private void SavePuzzleData()
        {
            if (!Manager.PlayableData.puzzleDataDic.ContainsKey(puzzleID))
                Manager.PlayableData.puzzleDataDic.Add(puzzleID, State);
            else
                Manager.PlayableData.puzzleDataDic[puzzleID] = State;

            Manager.PlayableData.SavePuzzleData();
        }

        // 조건 성공
        public void UpdateCondition(int index = -1, bool condition = true)
        {
            if (index == -1) // 조건 인덱스가 설정되지 않았다면 바로 클리어
            {
                OnClearPuzzle();
                return;
            }

            // 조건 인덱스 범위 초과
            if (conditions.Length <= index)
                return;

            // 조건 인덱스 상태변경
            conditions[index] = condition;

            if (CheckCondition())
                OnClearPuzzle();
        }
        private bool CheckCondition()
        {
            for (int i = 0; i < conditions.Length; i++)
            {
                if (!conditions[i])
                    return false;
            }
            return true;
        }

        public virtual void OnClearPuzzle()
        {
            Debug.Log($"ID : {puzzleID} 퍼즐 성공");

            // 아이템 추가
            OnClear?.Invoke();
            isClear = true;

            State = PuzzleState.Clear;

            // 다음 퍼즐 활성화
            if (nextPuzzleManager != null && nextPuzzleManager.State == PuzzleState.DisActive)
            {
                nextPuzzleManager.ChangeState(PuzzleState.Proceed);
            }

            // 아이템 보상 지급
            if (rewardItemIDList != null && rewardItemIDList.Count > 0)
            {
                Manager.Item.GetItem(rewardItemIDList, true);

                if (initSetting)
                {
                    //보상아이템 토스트 텍스트 출력
                    for (int i = 0; i < rewardItemIDList.Count; i++)
                    {
                        int itemID = Manager.Item.ItemDataDic[rewardItemIDList[i]].itemID;
                        string itemName = Manager.Item.ItemDataDic[rewardItemIDList[i]].itemName;
                        if (itemID == 1410003 || itemID == 1410004 || itemID == 1410005 || itemID == 1410006)
                        {
                            Manager.UI.OpenToast("톱니바퀴 X4");
                            return;
                        }
                        
                        Manager.UI.OpenToast(itemName);
                    }
                }
            }
                

            // 아이템 성공 처리
            if (successItemIDList != null && successItemIDList.Count > 0)
                Manager.Item.UseSuccessItem(successItemIDList);

            if (clearQuestID == -1) 
                return;
            Quest clearQuest = Manager.Quest.QuestDic[clearQuestID];

            // 퀘스트 예외처리 (이미 수락대기인 퀘스트 or 완료한 퀘스트)
            if (clearQuest == null) 
                return;
            if (clearQuest.State == QuestState.Clear || clearQuest.State == QuestState.Complete)
                return;

            clearQuest.ChangeState(QuestState.Clear);


            //클리어 사운드, 파티클
            if (initSetting)
            {
                Manager.Sound.PlaySFX(soundID);
                if (clearParticle != null) 
                {
                    clearParticle.gameObject.SetActive(true);
                    StartCoroutine(Extension.ActionDelay(1f, ()=>clearParticle.gameObject.SetActive(false)));
                }
            }
        }
    }
}
