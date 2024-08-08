using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CineController : MonoBehaviour
{
    public Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void Update()
    {
        var brain = Camera.main.GetComponent<CinemachineBrain>();

        if (brain != null)
        {
            var activeVirtualCamera = brain.ActiveVirtualCamera as CinemachineVirtualCamera;
            if (activeVirtualCamera != null)
            {
                mainCamera.transform.position = activeVirtualCamera.transform.position;
                mainCamera.transform.rotation = activeVirtualCamera.transform.rotation;
            }
        }
    }
}
