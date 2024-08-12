using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using Jc;
using UnityEngine.Events;

namespace JJH
{
    public class VideoOpening : MonoBehaviour
    {
        // 오프닝 타이밍 맞춰서 재생해줘야함 

        public VideoPlayer videoPlayer;

        [Tooltip("비디오 끝 난 상황 체크 -> true면 끝 ")]
        public bool isEnd = false;
        // 에셋번들도 시작 할 때 한 번만 다운 받기 때문에 
        // 이것도 그냥 한 번만 해주기 인데

        private void Awake()
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }

        private void Start()
        {
            Manager.PlayableData.LoadCineData();

            if (videoPlayer.clip.name == "Opening_1.0.4")
            {
                if (Manager.PlayableData.CinematicData.isOpening == true)
                {
                    Debug.Log("오프닝을 스킵합니다.");
                    gameObject.SetActive(false); // 비디오 끝나면 꺼주기 
                    Manager.Scene.LoadScene("Lobby");
                    Debug.Log("이즈 트루로 씬 전환 시작함");
                }
                else
                {
                    // Json 저장
                    Debug.Log("오프닝을 진행합니다.");
                    PlayVideo();
                }
            }

            if (videoPlayer.clip.name == "Ending_1.0.4")
            {
                if (Manager.PlayableData.CinematicData.isEnding == true)
                {
                    Application.Quit();
                }
                else
                {
                    PlayVideo();
                }
            }
        }
        public void PlayVideo()
        {
            gameObject.transform.parent = Camera.main.transform;

            gameObject.transform.localPosition = new Vector3(0, 0, 13f);
            gameObject.transform.localRotation = Quaternion.Euler(90, 180, 0);
            gameObject.transform.SetParent(null);

            //엔딩씬이면 
            if(videoPlayer.clip.name == "Ending_1.0.4")
            {
                StartCoroutine(StartDelayRoutine());
            }
            else // 오프닝 씬이면 루틴 없이 진행함. 
            {
                videoPlayer.Play();
            }
            // 비디오가 끝났을 때 진행될 이벤트 
            videoPlayer.loopPointReached += VideoEnd;
        }

        public void VideoEnd(VideoPlayer vp) // 매개변수 있음! 이벤트 등록 할 때 
        {
            isEnd = true;
            // 엔딩씬에서는 비디오 종료 후 게임 꺼주기.
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if (sceneName == "Ending") // 엔딩씬이라면
            {
                Debug.Log("비디오 엔드 엔딩");
                StartCoroutine(DelayRoutine());
            }
            else // 오프닝 씬 이라면 
            {
                gameObject.SetActive(false); // 비디오 끝나면 꺼주기 
                Debug.Log("비디오 오프닝 ");
                Manager.PlayableData.CinematicData.isOpening = true;
                Manager.PlayableData.SaveCineData();
                Manager.Scene.LoadScene("Lobby");
            }
        }

        private IEnumerator DelayRoutine()
        {
            yield return new WaitForSecondsRealtime(2f);
            // 엔딩까지 보고 나면 다시 opening 나오도록 

            Manager.PlayableData.CinematicData.isEnding = true;
            Manager.PlayableData.SaveCineData();
            yield return new WaitForSecondsRealtime(1f);          
            Application.Quit();

        }

        private IEnumerator StartDelayRoutine()
        {
            yield return new WaitForSecondsRealtime(5f);
            Debug.Log("비디오 플레이 시작");
            videoPlayer.Play();
        }
        private IEnumerator ActionDelay(float delayTime, UnityAction action, Coroutine thisRoutine = null)
        {
            yield return new WaitForSeconds(delayTime);
            action?.Invoke();
            if (thisRoutine != null)
                thisRoutine = null;
        }

        




    }
}


