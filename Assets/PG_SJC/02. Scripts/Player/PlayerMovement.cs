using JJH;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.XR;
using UnityEngine.XR.Interaction.Toolkit;

public class PlayerMovement : MonoBehaviour
{ 
    public static PlayerMovement instance;
    [SerializeField]
    private GameObject leftController;
    [SerializeField]
    private GameObject rightController;

    [SerializeField]
    private GameObject locomotion;
    [SerializeField]
    private TrackedPoseDriver trackedPose;
    [SerializeField]
    private CharacterController controller;

    [SerializeField]
    private bool isDebugMode = false;
    [SerializeField]
    private bool isPlayerEnable = false;
    public bool IsPlayerEnable 
    {
        get { return isPlayerEnable; }
        set 
        {
            isPlayerEnable = value;
            if(locomotion!=null)
            {
                locomotion.SetActive(value);
            }
            if(trackedPose!=null)
            {
                trackedPose.enabled = value;

            }
            if(controller!=null)
            {
                controller.enabled = value;
            }

            rightController.SetActive(value);
            leftController.SetActive(value);
        }
    }

    private void Awake()
    {
        instance = this;
        IsPlayerEnable = isDebugMode;
    }

    private void OnEnable()
    {
        // 플레이어 등록
        Manager.Camera.PlayerMovementSetup(this);
    }

    private void FixedUpdate()
    {
        // 중력 적용
        if(isPlayerEnable)
            controller.Move(Vector3.down * 9.81f);
    }
}
