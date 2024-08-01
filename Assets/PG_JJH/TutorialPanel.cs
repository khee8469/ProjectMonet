using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace JJH
{
    public class TutorialPanel : MonoBehaviour
    {
        [SerializeField]
        private PlayerPosition playerPos;

        [Tooltip("플레이어 위치")]
        public Transform playerTr;

        [SerializeField] private Button nextBtn;
        [SerializeField] private Button closeBtn;

        [Tooltip("페이지 인덱스")]
        private int currentPageIndex = 0;

        [Tooltip("각 스크립트가 가지고 있을 자신의 튜토리얼 페이지")]
        [SerializeField] List<GameObject> pages;

        [Tooltip("Next Button의 TEXT")]
        [SerializeField] private TextMeshProUGUI text;
        
        private void Awake()
        {
            nextBtn.onClick.AddListener(NextPage);
            closeBtn.onClick.AddListener(ExitBtn);
        }

        // 어차피 버튼을 통해서 얘네는 생성되니까 자기 자신이 뭔지 알 필요는 없지

        private void OnEnable()
        {
            currentPageIndex = 0; // 다시 켜질 때는 항상 0 으로 초기화 시킬 것. 
            ShowPage(currentPageIndex);
            if (playerTr != null)
            {
                Debug.Log("튜토리얼창 켜짐.");
                gameObject.transform.parent = playerTr.transform;
                gameObject.transform.localPosition = new Vector3(0, 0, 1.5f);
                gameObject.transform.localRotation = Quaternion.identity;
            }
        }
        public void ExitBtn()
        {
            if (playerTr != null)
            {
                gameObject.transform.parent = this.transform;
                gameObject.SetActive(false);
                currentPageIndex = 0; // 첫 페이지로 돌려주기.
                text.text = "다음";
            }
        }
        public void NextPage()
        {
            if (currentPageIndex < pages.Count-1 ) 
            {
                Debug.Log("다음");
                currentPageIndex++; // 페이지 숫자 업데이트 
                ShowPage(currentPageIndex); // 0번 페이지를 보여준 이후

                // 이게 눌렀을 때 바뀌는 거니까.. 여기서 "닫기"를 해줘야 할 듯
                if(currentPageIndex >= pages.Count-1 )
                {
                    text.text = "닫기";
                }          
            }
            else
            {
                ExitBtn(); // 나가기 시전 
            }
        }
        public void ShowPage(int pageIndex)
        {
            // 모든 페이지 비활성화
            for (int i = 0; i < pages.Count; i++)
            {
                pages[i].SetActive(false);
            }

            // 현재 페이지 활성화 
            pages[currentPageIndex].SetActive(true);
        }


    }

}

