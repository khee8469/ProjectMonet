using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using System.Linq;
using JJH;
using UnityEngine.Video;

namespace Jc
{
    public class OpeningScene : MonoBehaviour
    {
        [Header("비디오 플레이어")]
        [SerializeField]
        private VideoOpening video;

        [Header("UI 세팅")]
        [SerializeField]
        private TextMeshProUGUI titleTxt;
        [SerializeField]
        private TextMeshProUGUI loadTxt;
        [SerializeField]
        private TextMeshProUGUI fileSizeTxt;
        [SerializeField]
        private Slider loadSlider;

        [SerializeField]
        private Image fadeImage;

        //[Space(5)]
        //[Header("Addressable Assets 세팅")]
        //[SerializeField]
        //private AssetLabelReference itemLabel;
        //[SerializeField]
        //private AssetLabelReference environmentLabel;
        //[SerializeField]
        //private AssetLabelReference textureLabel;
        //[SerializeField]
        //private AssetLabelReference videoLabel;

        //private long patchSize;
        //private Dictionary<string, long> patchMap = new Dictionary<string, long>();

        private bool isDownloadFile = true;

        private void Start()
        {
            //StartCoroutine(OpeningRoutine());

            video.PlayVideo();
        }


        #region 어드레서블 에셋 번들 사용 시 
        //IEnumerator OpeningRoutine()
        //{
        //    yield return Addressables.InitializeAsync();
        //    titleTxt.text = "업데이트 확인중";            
        //    yield return CheckUpdate();

        //    if (!isDownloadFile)
        //        yield break;

        //    titleTxt.text = "업데이트 진행중";
        //    yield return PatchVideo();

        //    yield return PatchFiles();
        //}
        //#region 다운로드 체크
        //IEnumerator CheckUpdate()
        //{
        //    List<string> labels = new List<string>()
        //    {
        //        itemLabel.labelString,
        //        environmentLabel.labelString,
        //        textureLabel.labelString,
        //    };

        //    foreach (string label in labels)
        //    {
        //        var handle = Addressables.GetDownloadSizeAsync(label);
        //        yield return handle;
        //        Debug.Log(handle.Result);
        //        patchSize += handle.Result;
        //    }

        //    // 업데이트 할 파일이 존재할 경우
        //    if (patchSize > decimal.Zero)
        //    {
        //        isDownloadFile = true;

        //        fileSizeTxt.text = $"({GetFileSize(patchSize)})";
        //    }
        //    // 업데이트 할 파일이 존재하지 않는 경우
        //    else
        //    {
        //        isDownloadFile = false;
        //        yield return FakeLoading(2f);
        //        titleTxt.text = "게임에 입장합니다.";
        //        loadTxt.text = "(100%)";
        //        loadSlider.value = 1f;
        //        fileSizeTxt.text = $"(0 Bytes)";
        //        yield return new WaitForSeconds(1f);
        //        Manager.Scene.LoadScene("Lobby");
        //    }
        //}
        //private string GetFileSize(long byteCnt)
        //{
        //    string size = "0 Bytes";

        //    if(byteCnt >= 1073741824.0)
        //    {
        //        size = string.Format("{0:##.##}", byteCnt / 1073741824.0) + " GB";
        //    }
        //    else if (byteCnt >= 1048576.0)
        //    {
        //        size = string.Format("{0:##.##}", byteCnt / 1048576.0) + " MB";
        //    }
        //    else if (byteCnt >= 1024.0)
        //    {
        //        size = string.Format("{0:##.##}", byteCnt / 1024.0) + " KB";
        //    }
        //    else if (byteCnt > 0 && byteCnt < 1024.0)
        //    {
        //        size = byteCnt.ToString() + " Bytes";
        //    }

        //    return size;
        //}
        //#endregion

        //#region 다운로드

        //IEnumerator PatchVideo()
        //{
        //    // 비디오 에셋 로드 후 바로 플레이
        //    string label = videoLabel.labelString;
        //    var videoHandle = Addressables.GetDownloadSizeAsync(label);
        //    yield return videoHandle;
        //    Debug.Log("비디오 다운로드 결과 : " + videoHandle.Result);


        //    patchMap.Add(label, 0);
        //    var handle = Addressables.DownloadDependenciesAsync(label, false);

        //    while (!handle.IsDone)
        //    {
        //        patchMap[label] = handle.GetDownloadStatus().DownloadedBytes;
        //        yield return new WaitForEndOfFrame();
        //    }

        //    video.LoadVideo();

        //    patchMap[label] = handle.GetDownloadStatus().TotalBytes;
        //    Addressables.Release(handle);
        //}

        //IEnumerator PatchFiles()
        //{
        //    List<string> labels = new List<string>()
        //    {
        //        itemLabel.labelString,
        //        environmentLabel.labelString,
        //        textureLabel.labelString,            
        //    };

        //    foreach (string label in labels)
        //    {
        //        var handle = Addressables.GetDownloadSizeAsync(label);
        //        yield return handle;
                
        //        if (handle.Result != decimal.Zero)
        //        {
        //            StartCoroutine(DownLoadLabel(label));
        //        }
        //    }

        //    yield return CheckDownLoad();
        //}
        //IEnumerator DownLoadLabel(string label)
        //{
        //    patchMap.Add(label, 0);

        //    var handle = Addressables.DownloadDependenciesAsync(label, false);

        //    while(!handle.IsDone)
        //    {
        //        patchMap[label] = handle.GetDownloadStatus().DownloadedBytes;
        //        yield return new WaitForEndOfFrame();
        //    }

        //    patchMap[label] = handle.GetDownloadStatus().TotalBytes;
        //    Addressables.Release(handle);
        //}
        //IEnumerator CheckDownLoad()
        //{
        //    var total = 0f;
        //    loadTxt.text = "(0%)";
        //    while(true)
        //    {
        //        total += patchMap.Sum(tmp => tmp.Value);

        //        loadSlider.value = total / patchSize;
        //        loadTxt.text = $"({(int)(loadSlider.value * 100)}%)";

        //        if(total == patchSize)
        //        {
        //            // 오디오 플레이 체크
        //            while (!video.isEnd)
        //            {
        //                yield return new WaitForSeconds(0.1f);
        //            }

        //            yield return FakeLoading(2f);
        //            titleTxt.text = "게임에 입장합니다.";
        //            yield return new WaitForSeconds(0.5f);
        //            Manager.Scene.LoadScene("Lobby");
        //            break;
        //        }

        //        total = 0f;
        //        yield return new WaitForEndOfFrame();   
        //    }
        //}
        //#endregion

        //IEnumerator FakeLoading(float loadTime)
        //{
        //    float rate = 0f;
        //    while(rate < 1f)
        //    {
        //        rate += Time.deltaTime / loadTime;
        //        loadSlider.value = Mathf.Lerp(0.8f, 1f, rate);
        //        loadTxt.text = $"({(int)(loadSlider.value * 100)}%)";
        //        yield return null;
        //    }

        //    yield return FadeRoutine();

        //    yield return null;
        //}

        //IEnumerator FadeRoutine()
        //{
        //    Color startColor = new Color(0, 0, 0, 0);
        //    Color endColor = Color.black;
        //    float rate = 0f;
        //    while(rate < 1f)
        //    {
        //        fadeImage.color = Color.Lerp(startColor, endColor, rate);
        //        rate += Time.deltaTime / 2f;
        //        yield return null;
        //    }
        //}

        #endregion
    }
}
