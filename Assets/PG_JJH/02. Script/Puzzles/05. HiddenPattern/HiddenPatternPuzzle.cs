using Jc;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace JJH
{
    // 퍼즐 매니저
    public class HiddenPatternPuzzle : PaintRewardPuzzle
    {
        // 페인트 5번 퍼즐 

        /*[Header("원반 오브젝트 모음")]
        [Tooltip("원반 오브젝트들 ")]
        [SerializeField]
        private List<HiddenPatternObject> objects;*/

        [Tooltip("랜턴 참조 필요하다.")]
        [SerializeField] private HiddenPatternflashlight flashLight;

        /*[Tooltip("플레이어 레이어")]
        [SerializeField] private LayerMask layerMask;*/

        [Tooltip("trigger 되면 무조건 꺼줄 moon panel")]
        [SerializeField] private GameObject moonPanel;

        [Tooltip("퍼즐 완료 사운드")]
        [SerializeField] private int puzzleClearSound = 5200041;

        [Tooltip("패턴 클리어 시 배전판이 열리는 소리")]
        [SerializeField] private int puzzleSound21 = 5200021;

        [Tooltip("HintEffectSound -> 공통")]
        [SerializeField] private int hintSound = 5200045;



        private void Start()
        {

        }
        // 등대 밖으로 랜턴이 나갔을 시 원위치 복귀
        private void OnTriggerEnter(Collider other)
        {
            if (other.gameObject.CompareTag("FlashLight"))
            {
                // 그냥 멀리 날아가면 돌아오게?? 잡고 있는 중 체크 ㄴㄴ

                if(flashLight.firstInteractorSelecting != null) // NULL 이 아닐 때만 하는게 맞나? 
                {
                    
                    flashLight.interactionManager.SelectExit(flashLight.firstInteractorSelecting as IXRSelectInteractor, flashLight as IXRSelectInteractable);
                }

                flashLight.FlashLightReturn(); // 랜턴 원 위치 
            }

            // 달은 앞으로 퀘스트 깻을 때만 켜주는 식으로 한다.
            /*if(other.gameObject.CompareTag("Player"))
            {
                moonPanel.gameObject.SetActive(false);
            }*/
        }
        public override void OnClearPuzzle() // 온 클리어 퍼즐 --> 인스펙터 에서 할당해도 된다! 
        {
            // 퍼즐 완료 사운드 재생 ( 공통 사운드 )
            Manager.Sound.PlaySFX(puzzleClearSound);

            base.OnClearPuzzle();

            // 인벤토리로 톱니바퀴 지급해주기. 

        }

        // 사운드 중복 방지 위한 코루틴 써야 하나??? 


    }

}

