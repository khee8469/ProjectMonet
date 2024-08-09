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

        [Header("사운드")]
        [Tooltip("버튼 클릭 시 재생 할 사운드")]
        [SerializeField]
        private int systemSound_2 = 5100002;

        private void Start()
        {
            controllerCanvas.gameObject.SetActive(false);
            stageCanvas.gameObject.SetActive(false);
            menuCanvas.gameObject.SetActive(false);
            handCanvas.gameObject.SetActive(false);
        }

        public void ControllTuto()
        {
            if(controllerCanvas.gameObject.activeSelf == false)
            {
                SoundPlay();
                controllerCanvas.gameObject.SetActive(true);
            }
            
        }
        public void StageTuto()
        {
            if(stageCanvas.gameObject.activeSelf == false)
            {
                SoundPlay();
                stageCanvas.gameObject.SetActive(true);
            }
        }
        public void MenuTuto()
        {
            if (menuCanvas.gameObject.activeSelf == false)
            {
                SoundPlay();
                menuCanvas.gameObject.SetActive(true);
            }
                
        }
        public void HandTuto()
        {
            if(handCanvas.gameObject.activeSelf == false)
            {
                SoundPlay();
                handCanvas.gameObject.SetActive(true);
            }
        }

        public void SoundPlay()
        {
            Manager.Sound.PlaySFX(systemSound_2);
        }
    }
}

