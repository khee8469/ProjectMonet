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
    private LocomotionSystem locomotion;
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
            locomotion.enabled = value;
            trackedPose.enabled = value;
            controller.enabled = value;
        }
    }

    private void Awake()
    {
        instance = this;
        IsPlayerEnable = isDebugMode;
    }

    private void FixedUpdate()
    {
        // 중력 적용
        if(isPlayerEnable)
            controller.Move(Vector3.down * 9.81f);
    }
}
