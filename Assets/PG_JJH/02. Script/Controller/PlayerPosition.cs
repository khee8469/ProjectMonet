using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Jc;
using JJH;

namespace JJH
{
    public class PlayerPosition : MonoBehaviour
    {
        // 얘는 player에게 붙어 있는 스크립트 이므로 

        private void Start()
        {
            // 자기 자신의 트랜스폼을 저장 
            Manager.UI.playerTr = transform;
        }
        private void Update()
        {
            // 참조 제대로 되고 있음. 
        }
    }
}

