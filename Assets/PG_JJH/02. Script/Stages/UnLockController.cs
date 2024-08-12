using System;
using UnityEngine;
using JJH;
using Jc;

namespace JJH
{
    public class UnLockController : MonoBehaviour // 이거 어차피 로비에만 있어.
    {
        public StageDoor[] doors;  //상호작용 할 스테이지 입구 -> 여기에 완성된 그림 오브젝트를 넣어야 할듯?
        // 또는 1챕터는 기본으로 접근 가능해야 하다면 1챕터만 그냥 기본 상태랑 완성상태랑 차라리 두개 넣어두고
        // on off 되도 어차피 둘 다 1챕터로 연결해놓기도 괜찮음. 

        [Tooltip("UnLock 시에 열어 줄 커버")]
        [SerializeField] private GameObject [] coverArr; // 그냥 인스펙터에 순서 맞춰서 할당해주기 

        private void Start()
        {
            ChapterManager.Instance.stageEvent.AddListener(StageUnLock); //lobby 에서 씬의 해금 상태를 start 에서 체크 이벤트 등록???? 
            LoadStageData();
        }

        private void LoadStageData() // 저장된 스테이지 데이터 로드 
        {
            //Array.Sort(doors); //DoorId를 기준으로 정렬시도. --> 어차피 할당 순서대로 해놨음. 

            for (int i = 0; i < doors.Length; i++)    // 이게 List 라서 이렇게 하고 있는데 이거 배열로 바꿔서 한다면? 
            {
                bool isUnlocked = Manager.PlayableData.CanvasData.stageUnlockStatus[i]; // json에 저장된 bool 변수와 매칭해서 bool 값을 정해준다.
                if(i==0) // 아 이게 정렬 할 때 0 번 인덱스만 열리도록 해놔서 door ID가 겹치는 부분이 있으면 이거 안열림. 
                {
                    isUnlocked = true;
                    Manager.PlayableData.CanvasData.stageUnlockStatus[i] = isUnlocked; // 일단 0 번은 무조건 켜주기는 하는데... --> 첫 스테이지 이므로                 
                }
                // -1 --> everything .. 0 --> notthing 
                doors[i].interactionLayers = isUnlocked ? -1 : 0; // true면 만질 수 있도록 아니면 unlock 상태 . -1 이 everything임 

                if (doors[i].interactionLayers == -1)
                {
                    doors[i].UnLockRotation(); // 개방 시 회전 
                }



            }

            // 씬 start 에서 이젤 커버 벗겨줄지 말지를 결정함. 
            
            for(int i=1;i<doors.Length;i++)
            {
                if (Manager.PlayableData.CanvasData.stageUnlockStatus[i]==true) // 스테이지가 열려 있다면. --> cover 해제 
                {
                    if (coverArr[i-1]!=null)
                    {
                        coverArr[i-1].gameObject.SetActive(false); // Cover 꺼주기. --> 어차피 씬에 들어가서 퀘스트를 깨고 다시 로비로 와야 씬 열린거를 보기 때문에 
                    }
                }
            }
        }
        /*// interaction layer 를 바꿔줘서 더이상 select 하지 못하도록 만든다. 
        public void SaveStageData()  // 야 이거 Save 인데 왜 참조가 0 개인지?? 
        {
            for (int i = 0; i < doors.Length; i++)
            {
                ChapterManager.Instance.runtimeStageData.stageUnlockStatus[i] = doors[i].interactionLayers == -1;
            }
        }

        // bool 변수를 true로 만들어서 해방시킨다. 
        public void UnlockStage(int stageIndex)
        {
            if (stageIndex >= 0 && stageIndex < ChapterManager.Instance.runtimeStageData.stageUnlockStatus.Count)
            {
                ChapterManager.Instance.runtimeStageData.stageUnlockStatus[stageIndex] = true;
            }
        }*/
        private void StageUnLock(int number, bool unLock) // 여기 자체를 지금 ChapterManager로 옮겨줘야 할 것 같음.. 다른 씬에서도 써서 Json 저장 할 수 있도록. 
        {           
            if (number >= 0 && number < doors.Length)
            { 
                Manager.PlayableData.CanvasData.stageUnlockStatus[number] = unLock; // 사실 이거 어차피 무조건 트루긴 함.. 
                doors[number].interactionLayers = unLock ? -1 : 0; // Chapter에 이 부분은 빼고 옮겨줘도 될 것 같은데 어차피 unlock 에서 다시 start 에서 돌 고 있으니까.
                Manager.PlayableData.SaveCanvasData(); // 값 변경 시키고 여기서 저장. 
            }
        }


    }

}

