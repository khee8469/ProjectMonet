using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using JJH;

namespace JJH
{
    public class TutorialButton : MonoBehaviour
    {
        // 버튼에 할당해줘서 켜 줄 캔버스를 정해준다. 
        [Header("버튼에 on 할당 시켜 줄 튜토리얼 캔버스")]
        [SerializeField]
        private Canvas controllerCanvas;
        [SerializeField]
        private Canvas stageCanvas;
        [SerializeField]
        private Canvas menuCanvas;
        [SerializeField]
        private Canvas handCanvas;
        private void Start()
        {
            controllerCanvas.gameObject.SetActive(false);
            stageCanvas.gameObject.SetActive(false);
            menuCanvas.gameObject.SetActive(false);
            handCanvas.gameObject.SetActive(false);
        }

        public void ControllTuto()
        {
            controllerCanvas.gameObject.SetActive(true);
        }
        public void StageTuto()
        {
            stageCanvas.gameObject.SetActive(true);
        }
        public void MenuTuto()
        {
            menuCanvas.gameObject.SetActive(true);
        }
        public void HandTuto()
        {
            handCanvas.gameObject.SetActive(true);
        }
    }
}

