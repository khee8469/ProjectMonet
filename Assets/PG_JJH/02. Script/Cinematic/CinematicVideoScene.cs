using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class CineController : MonoBehaviour
{
    // 시네마틱 씬에서 재생 해 줄 Video 
    [Tooltip("재생 해 줄 비디오 컴포넌트")]
    [SerializeField] private VideoPlayer videoPlayer;

    [Tooltip("비디오 끝났을 때 로딩 해 줄 맵 --> Lobby")]
    [SerializeField] private const string sceneName = "Lobby";

    private IEnumerator Start()
    {
        // 로딩 중에 시작되는걸 방지 하기 위한 루틴 시간 
        TransObject();
        yield return new WaitForSecondsRealtime(3f);
        if(videoPlayer!=null)
        {
            PlayVideo();
        }
        else // Video 가 null 이면 씬으로 그냥 바로 리턴 
        {
            Manager.Scene.LoadScene(sceneName);
        }
    }

    private void PlayVideo()
    {
        videoPlayer.Play();
        videoPlayer.loopPointReached += VideoEnd;
    }

    private void TransObject()
    {
        gameObject.transform.parent = Camera.main.transform;
        gameObject.transform.localPosition = new Vector3(0, 0, 13f);
        gameObject.transform.localRotation = Quaternion.Euler(90, 180, 0);
        gameObject.transform.SetParent(null);
    }

    public void VideoEnd(VideoPlayer vp)
    {
        gameObject.SetActive(false); // 비디오 끝나면 꺼주기 
        Manager.Scene.LoadScene(sceneName);
    }
}
