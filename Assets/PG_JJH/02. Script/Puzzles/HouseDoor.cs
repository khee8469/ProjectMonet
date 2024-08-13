using Jc;
using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
namespace JJH

{
    public class HouseDoor : XRSocketInteractor, IPuzzleable
    {
        // 힌지 조인트 없이 그냥 콜라이더로 막고 있다가 열리면 쓰기
        // rotation 값 바꿔주기

        [Tooltip("회전시켜줄 door object")]
        [SerializeField] private Transform doorTr;

        [Tooltip("열쇠의 item ID ")]
        [SerializeField] private int keyID = 1410002;

        [Tooltip("5번 퍼즐 퍼즐 매니저")]
        [SerializeField] private HiddenPatternPuzzle puzzle;

        /*[Tooltip("문의 리지드 바디")]
        [SerializeField] private Rigidbody rb;*/

        [Tooltip("할당해 줄 문 오브젝트의 콜라이더")]
        [SerializeField] private Collider doorCollider;

        [Tooltip("잠겨 있는지 아닌지 판단 할 bool 변수")]
        [SerializeField] private bool isOpend;

        [Tooltip("문이 잠겨 있을 때의 사운드")]
        [SerializeField] private int doorSound_1 = 5300001;

        [Tooltip("열쇠로 연 순간의 사운드")]
        [SerializeField] private int doorSound_2 = 5300002;

        [Tooltip("열쇠 소리가 들리고 문이 움직일 때 들릴 소리")]
        [SerializeField] private int doorSound_3 = 5300003;

        [Tooltip("연속 사운드 재생 위한 배열")]
        private int[] sounds = new int[2];

        [Tooltip("6번 퀘스트 번호 -> 진행 중 이상일때만 문을 열어줄 수 있다.")]
        private int questID = 1510006;


        protected override void Awake()
        {
            base.Awake();
            RegistObject(puzzle);

            sounds[0] = doorSound_2;
            sounds[1] = doorSound_3;
        }

        // 열쇠 사운드 재생 후 문 사운드 연속 재생 하도록 
        // 문의 rotation 속도를 낮게 줘서 문 소리 들을 수 있도록 
        protected override void OnSelectEntered(SelectEnterEventArgs args)
        {
            // 퀘스트 진행 중인 상태에서만 열쇠 넣을 수 있도록 할 것. 

            base.OnSelectEntered(args);
            ItemObject item = args.interactableObject as ItemObject;
            // 동시에 퀘스트 진행중 이어야함. 
            if (item != null)
            {
                if (Manager.Quest.QuestDic[questID].State == QuestState.Clear ||
                    Manager.Quest.QuestDic[questID].State == QuestState.Proceed ||
                    Manager.Quest.QuestDic[questID].State == QuestState.Complete)
                {
                    if (item.ItemID == keyID)
                    {

                        Manager.Sound.PlaySFX(doorSound_2);

                        Rigidbody rb = item.GetComponent<Rigidbody>();
                        Collider col = item.GetComponent<Collider>();
                        DoorOpen();
                        Debug.Log("열쇠가 고정됨");

                        // 열쇠 고정 상태
                        rb.isKinematic = true;
                        rb.useGravity = false;
                        col.enabled = false;
                    }
                }
            }
            
        }
        public void DoorOpen()
        {
            //rb.isKinematic = true; // 문의 키네마틱 꺼주기 
            if (doorCollider != null)
            {
                doorCollider.enabled = false;
            }
            DoorRotation();
        }

        public void DoorRotation()
        {
            StartCoroutine(RotateOverTime());
        }

        private IEnumerator RotateOverTime()
        {

            float elapsedTime = 0.0f;
            Quaternion startingRotation = doorTr.localRotation;
            Quaternion targetRotation = Quaternion.Euler(0, 180, 0);
            Manager.Sound.PlaySFX(doorSound_3);

            while (elapsedTime < 2.5f)
            {
                doorTr.localRotation = Quaternion.Lerp(startingRotation, targetRotation, elapsedTime / 2.5f);
                elapsedTime += Time.deltaTime;
                yield return null;
            }

            doorTr.localRotation = targetRotation;
        }


        private void OnCollisionEnter(Collision collision)
        {
            if (isOpend == false) // 문이 닫혀 있는 상황에서 충돌하였을 때 사운드 재생
            {
                Manager.Sound.PlayContinousSFX(doorSound_1);
            }
        }

        // 임시로 호버 위치를 찾기 위함


        #region 퍼즐 인터페이스 오버라이드
        public void ActiveSetting()
        {
            isOpend = false;
        }

        public void CompleteSetting()
        {

            isOpend = true;
            DoorOpen();
        }

        public void DisActiveSetting()
        {
            isOpend = false;
        }

        public void RegistObject(PuzzleManager puzzle)
        {
            puzzle.puzzleObjects.Add(this);
        }

        public void UpdatePuzzleManager(PuzzleManager puzzle, int index = -1)
        {
            puzzle.UpdateCondition(index);
        }
        #endregion
    }

}

