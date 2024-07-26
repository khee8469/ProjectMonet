using Jc;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.MeshOperations;

public class PictureBook : MonoBehaviour, IPuzzleable
{
    [Header("에디터 세팅")]
    [SerializeField]
    private Animator anim;
    public Animator Anim { get { return anim; } set { anim = value; } }

    [SerializeField]
    private List<GameObject> pageGroup;  // 페이지 그룹
    private BookPage currentDepth;     // 현재 페이지
    public BookPage CurrentDepth {get { return currentDepth; } }

    [SerializeField]
    private int maxPage;
    [SerializeField]
    private int currentPage = -1;
    [SerializeField]
    private int prevPage = -1;

    #region 애니메이터 파라미터 캐싱
    public int id_NextPage;
    public int id_PrevPage;
    public int id_OpenBook;
    public int id_CloseBook;
    public int id_Success;
    #endregion

    private void Awake()
    {
        // 애니메이터 파라미터 캐싱
        id_NextPage = Animator.StringToHash("NextPage");
        id_PrevPage = Animator.StringToHash("PrevPage");
        id_OpenBook = Animator.StringToHash("OpenBook");
        id_CloseBook = Animator.StringToHash("CloseBook");
        id_Success = Animator.StringToHash("Success");
    }

    public void NextPage()
    {
        prevPage = currentPage;
        currentPage++;
        if (currentPage == 0)
            anim.SetTrigger(id_OpenBook);
        // 다음 페이지가 존재한다면
        else if (currentPage <= maxPage)
        { 
            anim.SetTrigger(id_NextPage);
            DisActivePageDepth();
        }
        // 다음 페이지가 없을 경우
        else
            currentPage = maxPage;
        prevPage = -1;
    }
    public void PrevPage()
    {
        prevPage = currentPage;
        currentPage--;
        // 이전 페이지가 존재한다면
        if (currentPage >= 0)
        {
            anim.SetTrigger(id_PrevPage);
            DisActivePageDepth();
        }
        // 최초 버튼 클릭 시
        else if(currentPage < -1)
        {
            currentPage = -1;
            NextPage();
        }
        // 이전 페이지가 존재하지 않을 경우
        else
        {
            currentPage = 0;
        }
        
        prevPage = -1;
    }

    #region 애니메이션 액션
    // 이전 페이지 비활성화
    public void DisActivePageDepth()
    {
        if(prevPage >= 0 && prevPage < pageGroup.Count)
        {
            pageGroup[prevPage].SetActive(false);
        }
    }

    // 현재 페이지 활성화
    public void ActivePageDepth()
    {
        if(currentPage >=0 && currentPage < pageGroup.Count)
        {
            pageGroup[currentPage].SetActive(true);
            currentDepth = pageGroup[currentPage].GetComponent<BookPage>();
        }
    }

    public void RegistObject(PuzzleManager puzzle)
    {
        throw new System.NotImplementedException();
    }
    public void UpdatePuzzleManager(PuzzleManager puzzle, int index = -1)
    {
        throw new System.NotImplementedException();
    }
    public void ActiveSetting()
    {
        throw new System.NotImplementedException();
    }
    public void DisActiveSetting()
    {
        throw new System.NotImplementedException();
    }
    public void CompleteSetting()
    {
        anim.SetBool(id_Success, true);
    }
    #endregion
}
