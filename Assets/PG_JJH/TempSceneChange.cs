using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TempSceneChange : MonoBehaviour
{
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Manager.Scene.LoadScene("Stage_1");
        }
    }
}
