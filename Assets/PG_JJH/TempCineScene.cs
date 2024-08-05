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
            if(Input.GetKeyDown(KeyCode.V))
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("KSK_Stage_1");
            }
        }
    }
}

