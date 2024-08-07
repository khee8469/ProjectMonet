using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.Video;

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

        private void Start()
        {
            Manager.PlayableData.LoadCineData();

            if (videoPlayer.clip.name == "Opening_1.0.4")
            {
                if (Manager.PlayableData.CinematicData.isOpening == true)
                {
                    gameObject.SetActive(false); // 비디오 끝나면 꺼주기 
                    Manager.Scene.LoadScene("Lobby");
                }
                else
                {
                    // Json 저장               
                    PlayVideo();
                }
            }
            
            if(videoPlayer.clip.name == "Ending_1.0.4")
            {
                if(Manager.PlayableData.CinematicData.isEnding ==true)
                {
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
                    Debug.Log("이미 한 번 엔딩을 봤으면 바로 꺼짐");
#else
            Application.Quit();
#endif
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

            videoPlayer.Play();

            // 비디오가 끝났을 때 진행될 이벤트 
            videoPlayer.loopPointReached += VideoEnd;
        }

        public void VideoEnd(VideoPlayer vp) // 매개변수 있음! 이벤트 등록 할 때 
        {
            gameObject.SetActive(false); // 비디오 끝나면 꺼주기 
            isEnd = true;

            // 엔딩씬에서는 비디오 종료 후 게임 꺼주기.
            string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
            if(sceneName=="Ending") // 엔딩씬이라면
            {
                StartCoroutine(DelayRoutine());
            }
            else // 오프닝 씬 이라면 
            {
                Manager.PlayableData.CinematicData.isOpening = true;
                Manager.PlayableData.SaveCineData();
                Manager.Scene.LoadScene("Lobby");
            }

            // Json save 로 영상 다시 안 틀기.
            //Manager.PlayableData.CinematicData.isOpening = true; // true로 값 변경 
            // Manager.PlayableData.SaveCineData();  // 일단 영상 확인 계속 해야 하니까 주석처리 해놓고 나중에풀기 
        }

        /*private IEnumerator DelayRoutine()
        {
            yield return new WaitForSecondsRealtime(2f);
            Manager.PlayableData.CinematicData.isEnding = true;
            Manager.PlayableData.SaveCineData();
            UnityEditor.EditorApplication.isPlaying = false;
        }*/

        private IEnumerator DelayRoutine()
        {
            yield return new WaitForSecondsRealtime(2f);
            Manager.PlayableData.CinematicData.isEnding = true;
            Manager.PlayableData.SaveCineData();
            Application.Quit();

        }


    }
}


