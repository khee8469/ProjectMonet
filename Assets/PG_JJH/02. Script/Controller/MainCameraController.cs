using EPOOutline;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
[RequireComponent(typeof(Outliner))]
public class MainCameraController : MonoBehaviour
{
    // 흑백 효과를 적용할 그냥 메인 카메라. --> 기본 카메라이고 그냥 기본 카메라로 쓴다.
    // 글로벌 블룸을 받을 카메라. 

    public Camera mainCamera;
    public Camera subCamera;

    [Tooltip("카메라의 OutLiner")]
    [SerializeField] private Outliner outliner;

    // 메인카메라의 블룸 마스크 -> everything 
    // 서브카메라의 블룸 마스크 --> 로컬블룸 
    // 카메라의 Outliner 컨트롤

    private void Start()  
    {
        subCamera.transform.SetParent(mainCamera.transform);
        subCamera.transform.localPosition = Vector3.zero;
        subCamera.transform.localRotation = Quaternion.identity;

        mainCamera.depth = 0;
        subCamera.depth = 1;

        SetUpSubCamera();
        SetUpMainCamera();
        Manager.UI.CameraInit();

        outliner = GetComponent<Outliner>();
        // 카메라의 아웃라인 효과 크게 만들기 
        outliner.BlurShift = 1.5f;
        outliner.DilateShift = 1.5f;
        outliner.DilateIterations = 1;

    }

    private void SetUpMainCamera()
    {
        mainCamera.clearFlags = CameraClearFlags.Skybox;
        //mainCamera.cullingMask = LayerMask.GetMask("Everything");

        UniversalAdditionalCameraData mainCamera1 = mainCamera.GetComponent<UniversalAdditionalCameraData>();
        if(mainCamera1 != null )
        {
            mainCamera1.renderPostProcessing = true;
           // mainCamera1.volumeLayerMask = LayerMask.GetMask("GlobalVolume");
        }


    }

    private void SetUpSubCamera()
    {
        // Depth only -> 서브 카메라가 메인 카메라의 정보를 덮어 쓰지 않으면서 메인 카메라의 결과 위에 추가적인 요소를 렌더링한다. 
        subCamera.clearFlags = CameraClearFlags.Depth;
        subCamera.depth = mainCamera.depth + 1;
        // 컬링 마스크를 통해 특정 레이어에 있는 객체만 렌더링 가능하다. 
        //subCamera.cullingMask = LayerMask.GetMask("LocalVolume");
        
        
        // 0 보다 1이 위에 그려진다. -> 메인 위에 서브 카메라 렌더링을 그리기 위함. 
        UniversalAdditionalCameraData subCamera1 = subCamera.GetComponent<UniversalAdditionalCameraData>();
        if(subCamera != null)
        {
            subCamera1.renderPostProcessing = true;
            //subCamera1.volumeLayerMask = LayerMask.GetMask("LocalVolume"); // ui , slot , localVolume 3종류 
            //subCamera1.clearDepth = false; --> 이거 clearDepth 빼줘야함.
        }
        


    }


    // 그림 완성 후 사용 할 모네 셰이더 
    public void MonetSettings()
    {

    }


}
