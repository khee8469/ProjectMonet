using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using JJH;

namespace JJH
{
    public class TimeLineController : MonoBehaviour
    {
        [SerializeField]
        private PlayableDirector timeLine;

        [Tooltip("타임 라인의 End 타임")]
        [SerializeField] private float endTime;

        [Tooltip("TimeLine이 끝났을 시 로딩 해 줄 씬 --> Lobby or ending")]
        [SerializeField] private string roadingScene;

        private void Awake()
        {
            timeLine = GetComponent<PlayableDirector>();
        }

        private void Start()
        {
            timeLine.stopped += TimeLineEnd; // 타임라인이 끝났을 때 전환해 줄 이벤트 
        }

        public void TimeLineEnd(PlayableDirector director)
        {
            Debug.Log("타임 라인 엔드");
            if(Application.isPlaying) // play를 종료시에도 end가 발생이 되기 때문에 오류 방지 
            {
                Manager.Scene.LoadScene(roadingScene);
            }
            
        }

        private void OnDestroy()
        {
            if(timeLine != null )
            {
                timeLine.stopped -= TimeLineEnd; // 씬 파괴될 때 이벤트 해제 
            }
        }

    }
}


