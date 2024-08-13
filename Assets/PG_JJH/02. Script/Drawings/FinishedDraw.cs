using Jc;
using JJH;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
public class FinishedDraw : MonoBehaviour
{
    // 얘는 완성된 그림 오브젝트임 -->
    [Header("isColored 연계 된 스테이지 번호 -> 1챕터 부터 0 번 ")]
    public int drawID; // 0 부터 해서 그냥 한번에 함수에 같이 같은 값으로 붙여주자.
    SpriteRenderer spriteRenderer;
    private float alphaValue;
    public static UnityEvent<int> FinishAlphaUp = new UnityEvent<int>();
    [Tooltip("채색이 완료 될 시에 완료 될 퀘스트 아이디 할당.")]
    public int CompleteQuestID;

    [Tooltip("그림이 완전히 완료되었을 때 재생해 줄 사운드")]
    [SerializeField] private int drawSound_8 = 5200053;

    [Tooltip("그림이 완성되었을 때 load 해 줄 씬")]
    [SerializeField] private string cinematicScene;

    [Tooltip("그림 완성되었을 때 재생해 줄 파티클")]
    [SerializeField] private Transform particlePos;


    // 챕터에 있는 완성 그림에 이거 있어야함. 

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        alphaValue = spriteRenderer.color.a;
        if(particlePos != null)
        {
            particlePos.gameObject.SetActive(false);
        }
        
    }
    void Start()
    {
        Color color = spriteRenderer.color;
        if (ChapterManager.is_Colored[drawID] == true)  // 그런데 왜 이즈 컬러드로 이즈컬러드는 자기 자신의 알파값임.. 체크를 하는거지??? --> 그야 자기가 완성되면 다음 커버를 참조하고 있으니까 
        {
            alphaValue = 1f; //켜져있으면.           
        }
        else
        {
            alphaValue = 0f; // 꺼져있으면
        }

        if (drawID==3) //4번 스테이지는 그냥 켜주자. 
        {
            alphaValue = 1f;
        }

        color.a = alphaValue;
        spriteRenderer.color = color; // 변경된 알파 값을 반영합니다.
        FinishAlphaUp.AddListener(finishedPaint_AlphaUp);
    }
    public void finishedPaint_AlphaUp(int number)
    {
        Debug.Log("원본이미지 알파값 이벤트 발생 ");
        if (number == drawID)
        {
            Color color = spriteRenderer.color;
            color.a = 1f; // 1로 돌려주기.
            spriteRenderer.color = color; //구조체라 다시 대입 필요
            QuestComplete(CompleteQuestID);  // 해당하는 그림이 알파 업 될 때 해당 퀘스트도 진행 상태로 변경해주기.
        }
    }

    // 색칠하기 퀘스트를 clear 상태로 바꿔준다. 
    public void QuestComplete(int questID)
    {
        Debug.Log("QuestComplete");
        if (questID < 1)
            return;
        if (!Manager.Quest.QuestDic.ContainsKey(questID))
        {
            Debug.Log($"{questID} : 퀘스트가 존재하지 않습니다.");
            return;
        }
        Quest quest = Manager.Quest.QuestDic[questID];
        if (quest.State == QuestState.Clear || quest.State == QuestState.Complete)
            return;

        quest.ChangeState(QuestState.Clear);
        coroutine = StartCoroutine(startSound());

    }

    Coroutine coroutine = null;

    private IEnumerator startSound()
    {
        Debug.Log("Finished 진입");
        PlayerMovement.instance.IsPlayerEnable = false;
        yield return new WaitForSeconds(1f);
        Manager.Sound.PlaySFX(drawSound_8);
        if(particlePos!=null)
        {
            particlePos.gameObject.SetActive(true);
        }    
        yield return new WaitForSecondsRealtime(1.5f);
        if (particlePos != null)
        {
            particlePos.gameObject.SetActive(false);
        }    
        yield return new WaitForSecondsRealtime(0.5f);

        if (cinematicScene != null)
        {
            Manager.Sound.StopBGM(); 
            
            Manager.Scene.LoadScene(cinematicScene);
        }
        yield return null;
    }
}