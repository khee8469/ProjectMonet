using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Cinemachine;
using UnityEngine.InputSystem.XR;
using static UnityEngine.SpatialTracking.TrackedPoseDriver;

namespace Jc
{
    public class CameraManager : Singleton<CameraManager>
    {
        [Header("메인 카메라")]
        public Camera mainCamera;
        private CinemachineBrain cinemachineBrain;

        private PlayerMovement playerMovement;

        private int originBlendStyle = 0;
        private float originBlendTime = 0f;

        [Header("플레이어 메인 카메라")]
        public CinemachineVirtualCamera playerVC;

        private CinemachineVirtualCamera currentVC;

        // 메인 카메라 및 시네머신 브레인 초기세팅
        public void MainCameraSetting()
        {
            mainCamera = Camera.main;
            cinemachineBrain = mainCamera.GetComponent<CinemachineBrain>();
            if (cinemachineBrain == null) return;
            originBlendStyle = (int)cinemachineBrain.m_DefaultBlend.m_Style;
            originBlendTime = cinemachineBrain.m_DefaultBlend.m_Time;
        }

        // 플레이어 세팅
        public void PlayerMovementSetup(PlayerMovement playerMM)
        {
            playerMovement = playerMM;
        }

        // 플레이어 메인 카메라 세팅 (씬 변경될때마다 호출)
        public void PlayerCameraSetUp(CinemachineVirtualCamera playerVC)
        {
            this.playerVC = playerVC;

            // 기존 카메라 우선순위 적용
            if (currentVC != null)
                currentVC.Priority = 0;

            currentVC = playerVC;
            currentVC.Priority = 1;
            // 플레이어 움직임 활성화
            if(playerMovement != null && !playerMovement.IsPlayerEnable)
                playerMovement.IsPlayerEnable = true;
        }

        // 카메라 우선순위 세팅
        /// <summary>
        /// 인게임 시네머신 카메라 액션
        /// </summary>
        /// <param name="vc">타깃 카메라 (null = 플레이어 카메라로 전환)</param>
        /// <param name="style">시네머신 블렌딩 스타일</param>
        /// <param name="blendTime">블렌딩 타임</param>
        public void SetPriority(CinemachineVirtualCamera vc = null, int style = -1, float blendTime = -1f)
        {
            if (playerVC == null || currentVC == null)
            {
                Debug.Log("메인 카메라가 존재하지 않습니다.");
                return;
            }

            if (mainCamera == null)
                MainCameraSetting();

            // 블렌드 타입 세팅
            if (style == -1)
                cinemachineBrain.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)originBlendStyle;
            else
                cinemachineBrain.m_DefaultBlend.m_Style = (CinemachineBlendDefinition.Style)style;

            if (blendTime == -1f)
                cinemachineBrain.m_DefaultBlend.m_Time = originBlendTime;
            else
                cinemachineBrain.m_DefaultBlend.m_Time = blendTime;

            if (vc == null)
            {
                if (currentVC != null)
                    currentVC.Priority = 0;
                currentVC = playerVC;
                StartCoroutine(Extension.ActionDelay(blendTime, () => playerMovement.IsPlayerEnable = true));
            }
            else
            {
                playerMovement.IsPlayerEnable = false;
                currentVC = vc;
            }

            currentVC.Priority = 1;
        }
    }
}