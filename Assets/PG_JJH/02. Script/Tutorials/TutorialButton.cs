using System.Collections.Generic;
using UnityEngine;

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

        [Header("foreach 돌려 줄 List")]
        [SerializeField] private List<Canvas> canvasList;


        [Header("사운드")]
        [Tooltip("버튼 클릭 시 재생 할 사운드")]
        [SerializeField]
        private int systemSound_2 = 5100002;

        // 여기서 panel 중에 하나라도 이미 켜져 있다면. return 을 떼려서 두 개 켜지지 않도록 해야한다.
        // foreach 돌려서 하나라도 켜져 있으면 그냥 true 일 때 return 때려주자. 


        private void Start()
        {
            controllerCanvas.gameObject.SetActive(false);
            stageCanvas.gameObject.SetActive(false);
            menuCanvas.gameObject.SetActive(false);
            handCanvas.gameObject.SetActive(false);
        }

        public void ControllTuto()
        {
            foreach (Canvas c in canvasList)
            {
                if(c.gameObject.activeSelf)
                {
                    return;
                }
            }
            SoundPlay();
            controllerCanvas.gameObject.SetActive(true);

        }
        public void StageTuto()
        {
            foreach (Canvas c in canvasList)
            {
                if (c.gameObject.activeSelf)
                {
                    return;
                }
            }

            SoundPlay();
            stageCanvas.gameObject.SetActive(true);
        }
        public void MenuTuto()
        {
            foreach (Canvas c in canvasList)
            {
                if (c.gameObject.activeSelf)
                {
                    return;
                }
            }

            SoundPlay();
            menuCanvas.gameObject.SetActive(true);

        }
        public void HandTuto()
        {
            foreach (Canvas c in canvasList)
            {
                if (c.gameObject.activeSelf)
                {
                    return;
                }
            }

            SoundPlay();
            handCanvas.gameObject.SetActive(true);
        }

        public void SoundPlay()
        {
            Manager.Sound.PlaySFX(systemSound_2);
        }
    }
}

