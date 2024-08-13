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
        [SerializeField]
        private TutorialPanel[] TutorialPanel;
        private void Start()
        {
            // 자기 자신의 트랜스폼을 저장 
            Manager.UI.playerTr = transform;

            if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name != "Lobby")
                return;

            for(int i=0;i<TutorialPanel.Length; i++)
            {
                TutorialPanel[i].playerTr = transform;
            }
        }
    }
}

