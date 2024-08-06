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

        // 오프닝 씬 로딩 루틴에서 이거 추가해서 돌리는거 나쁘지 않긴 한데
        // 1920  x 1080 사이즈 맞춰주기 

        public VideoPlayer videoPlayer;

        [Tooltip("비디오 끝 난 상황 체크 -> true면 끝 ")]
        public bool isEnd = false;

        public string videoAssetName;
        // 에셋번들도 시작 할 때 한 번만 다운 받기 때문에 
        // 이것도 그냥 한 번만 해주기 인데

        private void Awake()
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }
        public void LoadVideo()
        {
            Addressables.LoadAssetAsync<VideoClip>(videoAssetName).Completed +=
            (AsyncOperationHandle<VideoClip> handle) =>
            {
                videoPlayer.clip = handle.Result;
                PlayVideo();
            };
        }
        private void PlayVideo()
        {
            gameObject.transform.parent = Camera.main.transform;

            gameObject.transform.localPosition = new Vector3(0, 1f, 13f);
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
            if(sceneName=="Ending")
            {
#if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
            }
            // Json save 로 영상 다시 안 틀기.
            //Manager.PlayableData.CinematicData.isOpening = true; // true로 값 변경 
            // Manager.PlayableData.SaveCineData();  // 일단 영상 확인 계속 해야 하니까 주석처리 해놓고 나중에풀기 
        }

    }
}


