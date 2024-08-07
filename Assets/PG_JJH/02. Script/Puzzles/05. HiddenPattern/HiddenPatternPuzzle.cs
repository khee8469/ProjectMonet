using Jc;
using System.Collections;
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


        [Header("사운드 및 이펙트")]
        [Space(5)]
        // 이 세개의 사운드를 배열로 만들어서 재생해보기. 
        [Tooltip("퍼즐 완료 사운드 --> puzzle manager에서 재생됨 -->  여기서 재생 할 필요 x ")]
        [SerializeField] private int puzzleClearSound = 5200041;

        [Tooltip("패턴 클리어 시 배전판이 열리는 소리")]
        [SerializeField] private int puzzleSound21 = 5200021;

        [Tooltip("HintEffectSound -> 공통")]
        [SerializeField] private int hintSound = 5200045;

        [Tooltip("퍼즐 완료 이펙트를 발생 시킬 위치 ")]
        [SerializeField] private Transform clearPos;

        [Tooltip("퍼즐 힌트 이펙트를 발생 시킬 위치 ")]
        [SerializeField] private Transform hintPos;


        [Tooltip(" 사운드 배열")]
        private int[] sounds = new int[2];

        private void Awake()
        {
            clearPos.gameObject.SetActive(false);
            hintPos.gameObject.SetActive(false);
        }



        private void Start()
        {
            sounds[0] = puzzleSound21;
            sounds[1] = hintSound;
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

        }
        public override void OnClearPuzzle() // 온 클리어 퍼즐 --> 인스펙터 에서 할당해도 된다! 
        {
            base.OnClearPuzzle();
            Manager.Sound.PlaySerialSFX(sounds);
            ParticlePlay();
        }

        public void ParticlePlay()
        {
            // 이것도 그냥 on off 방식으로 하기.
            StartCoroutine(ParticleRoutine());
        }

        private IEnumerator ParticleRoutine()
        {
            clearPos.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(2f);
            clearPos.gameObject.SetActive(false);
            hintPos.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(3f);
            hintPos.gameObject.SetActive(false);
            yield return null;

        }



    }

}

