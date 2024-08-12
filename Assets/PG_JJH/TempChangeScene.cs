using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempChangeScene : MonoBehaviour
{
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha5))
        {
            Manager.Scene.LoadScene("Lobby_JJH");
        }


        if(Input.GetKeyDown(KeyCode.Alpha6))
        {
            Manager.Scene.LoadScene("Stage_2_JJH");
        }
    }
}
