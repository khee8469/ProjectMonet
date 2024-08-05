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
                // 그냥 매니지먼트로 로드하고 로드하기 전에 가림막 세우는게 나을 수도 있음. 
                // 만약 로딩루틴 사용했을 때 오류 생긴다면... 
                //UnityEngine.SceneManagement.SceneManager.LoadScene("KSK_Stage_1");

                // 그런데 에셋번들 쓰면 어차피 무조건 이거로 로딩루틴 돌려야 할듯? 
                
                Manager.Scene.LoadScene("KSK_Stage_1");

            }
        }
    }
}

