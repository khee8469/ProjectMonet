using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JJH;
using UnityEngine.SceneManagement;

namespace JJH
{
    public class TempCineScene : MonoBehaviour
    {
        private void Update()
        {
            if(Input.GetKeyDown(KeyCode.Alpha3))
            {      
                Manager.Scene.LoadScene("KSK_Stage_1");

            }

            if (Input.GetKeyDown(KeyCode.Alpha4))
            {
                Manager.Scene.LoadScene("KSK_Stage_2");

            }

            if (Input.GetKeyDown(KeyCode.Alpha5))
            {
                Manager.Scene.LoadScene("KSK_Stage_3");

            }
        }
    }
}

