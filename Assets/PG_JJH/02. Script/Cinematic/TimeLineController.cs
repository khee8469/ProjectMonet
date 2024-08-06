using UnityEngine;
using UnityEngine.Playables;

namespace JJH
{
    public class TimeLineController : MonoBehaviour
    {
        [SerializeField]
        private PlayableDirector timeLine;

        [Tooltip("타임 라인의 End 타임")]
        [SerializeField] private float endTime;

        [Tooltip("TimeLine이 끝났을 시 로딩 해 줄 씬 --> Lobby or ending .. but 4스테이지 안써서 all roading")]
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
            if(Manager.Scene!=null)
            {
                Manager.Scene.LoadScene(roadingScene);
            }       
        }
        private void OnDestroy()
        {
            if (timeLine != null)
            {
                timeLine.stopped -= TimeLineEnd; // 씬 파괴될 때 이벤트 해제 
            }
        }

    }
}


