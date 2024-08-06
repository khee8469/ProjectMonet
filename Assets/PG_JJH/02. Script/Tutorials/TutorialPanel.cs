using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using JJH;
using Jc;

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

        [Header("사운드")]
        [Tooltip("다음 버튼 클릭 사운드")]
        [SerializeField] private int systemSound3 = 5100003;

        [Tooltip("닫기 버튼 클릭 사운드")]
        [SerializeField] private int systemSound4 = 5100004; 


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
                gameObject.transform.SetParent(playerTr.transform);
                gameObject.transform.localPosition = new Vector3(0, 0, 1.5f);
                gameObject.transform.localRotation = Quaternion.identity;
            }
        }
        // 닫기 버튼 클릭 
        public void ExitBtn()
        {
            if (playerTr != null)
            {
                Manager.Sound.PlaySFX(systemSound4);
                gameObject.transform.SetParent(null);
                gameObject.SetActive(false);
                currentPageIndex = 0; // 첫 페이지로 돌려주기.
                text.text = "다음";
            }
        }

        // 다음 버튼 클릭 
        public void NextPage()
        {
            if (currentPageIndex < pages.Count-1 ) 
            {
                currentPageIndex++; // 페이지 숫자 업데이트 
                ShowPage(currentPageIndex); // 0번 페이지를 보여준 이후
                // 연속으로 누르면 시작 하는 부분의 사운드만 계속 재생되도록 함. (중첩 재생 x )
                Manager.Sound.PlaySFX(systemSound3, false);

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

