using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;
using UnityEngine.XR.Interaction.Toolkit;

namespace JJH
{
    public class VideoOpening : MonoBehaviour
    {
        // 오프닝 타이밍 맞춰서 재생해줘야함 

        // 오프닝 씬 로딩 루틴에서 이거 추가해서 돌리는거 나쁘지 않긴 한데
        // 1920  x 1080 사이즈 맞춰주기 

        private VideoPlayer videoPlayer;

        [SerializeField]
        private LocomotionSystem locomotion;

        [Tooltip("이미지를 재생 해 줄 렌더텍스처")]
        private RenderTexture renderTexture;

        [Tooltip("영상 재생해 줄 게임오브젝트")]
        [SerializeField]
        private GameObject displayObject;

        [Tooltip("플레이어의 pos 트랜스폼")]
        [SerializeField]
        private PlayerPosition playerPos;
        

        private void Awake()
        {
            videoPlayer = GetComponent<VideoPlayer>();
            locomotion.enabled = false;
        }

        private void Start()
        {
            Manager.PlayableData.LoadCineData();
            // json 체크로 play 하거나 또는 바로 다음 씬 로딩 해주기.
            if(Manager.PlayableData.CinematicData.isOpening == true)
            {
                gameObject.SetActive(false); // 안보이게 없애주기 
                Manager.Scene.LoadScene("Lobby");
            }
            else
            {
                /*renderTexture = new RenderTexture(1920, 1080, 0);
                renderTexture.Create();
                // VideoPlayer의 TargetTexture를 생성한 RenderTexture로 변경
                videoPlayer.targetTexture = renderTexture;
                displayObject.GetComponent<Renderer>().material.mainTexture = renderTexture;*/

                gameObject.transform.parent = playerPos.transform;
                gameObject.transform.localPosition = new Vector3(0, 0, 5f);
                gameObject.transform.localRotation = Quaternion.Euler(90, 180, 0);

                videoPlayer.Play();
                videoPlayer.loopPointReached += VideoEnd;
            }
        }

        public void VideoEnd(VideoPlayer vp) // 매개변수 있음! 이벤트 등록 할 때 
        {
            Debug.Log("비디오 종료");
            Debug.Log($"{videoPlayer.length}");

            // Json save 로 영상 다시 안 틀기.
            Manager.PlayableData.CinematicData.isOpening = true; // true로 값 변경 
            // Manager.PlayableData.SaveCineData(); --> 일단 영상 확인 계속 해야 하니까 주석처리 해놓고 나중에풀기 
            Manager.Scene.LoadScene("Lobby");
        }

    }
}


