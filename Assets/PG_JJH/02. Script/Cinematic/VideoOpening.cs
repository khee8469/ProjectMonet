using UnityEngine;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;

namespace JJH
{
    public class VideoOpening : MonoBehaviour
    {
        // 오프닝 타이밍 맞춰서 재생해줘야함 

        // 오프닝 씬 로딩 루틴에서 이거 추가해서 돌리는거 나쁘지 않긴 한데



        private VideoPlayer video;

        [SerializeField]
        private LocomotionSystem locomotion;


        private void Awake()
        {
            video = GetComponent<VideoPlayer>();
            locomotion.enabled = false;
        }

        private void Start()
        {
            // json 체크로 play 하거나 또는 바로 다음 씬 로딩 해주기.


            video.Play();
            video.loopPointReached += VideoEnd;


        }


        public void VideoEnd(VideoPlayer vp) // 매개변수 있음! 이벤트 등록 할 때 
        {
            Debug.Log("비디오 종료");
            Debug.Log($"{video.length}");

            // Json save 로 영상 다시 안 틀기.

        }

    }
}


