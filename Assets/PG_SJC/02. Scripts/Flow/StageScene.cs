using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JJH;
using UnityEngine.Rendering.Universal;
using UnityEngine.Rendering;
using Jc;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UIElements;

namespace JJH
{
    public class StageScene : BaseScene
    {
        private ColorAdjustments colorAdjustments;

        // SceneID 맞춰서 포스트 프로세싱 적용 
        [SerializeField] private int SceneID;
        [SerializeField] Volume globalVolume;
        [Tooltip("맵이 컬러로 변했으면 더 이상 로컬 카메라가 의미가 없어지므로 로컬 카메라 꺼주기???.")]
        [SerializeField] Camera localCamera;

        // 로딩 루틴 별로 카메라 찾아서 포스트 프로세싱 조절 해줄 것 

        // 임시 체크

        // PC 연결 -> 완전히 괜찮으면 
        [Space(10)]
        [Header("-------- 어드레서블 세팅 --------")]
        [Space(3)]
        [Header("씬 환경 에셋 레퍼런스 (Addressable Assets)")]
        [SerializeField]
        private AssetReference envRef;

        [Tooltip("로딩 루틴 여러번 진행 방지 bool 변수")]
        [SerializeField] private bool isRoutine;

        private void Awake()
        {
            //uiCamera.gameObject.SetActive(false); // 기본적으로는 꺼준다. 
            Debug.Log("씬 전환 Awake");
        }

        public override IEnumerator LoadingRoutine()
        {
            if (isRoutine == true)
            {
                yield break;
            }

            isRoutine = true; // true로 변경. -> 중복 루틴 실행 방지
            Debug.Log("씬 전환 로딩 루틴");

            if (ChapterManager.is_Colored[SceneID] == true) // true 라면 흑백효과 풀기. --> 챕터1 이 0 번 ? 
            {
                if (globalVolume != null)
                {
                    if (globalVolume.profile.TryGet<ColorAdjustments>(out colorAdjustments))
                    {
                        colorAdjustments.saturation.value = 0f; // 0 이 흑백 해제.
                        if(localCamera != null)
                        {                           
                            localCamera.enabled = false;
                            globalVolume.enabled = false;
                        }
                    }
                }
                // 그림이 완성된 상태로 들어오게 되면 모네풍 셰이더 On 해줄것.
                //ChangeFeature(true);
            }
            else // true가 되지 않은 상태라면 흑백효과 그대로 적용 
            {
                if (globalVolume != null)
                {
                    if (globalVolume.profile.TryGet<ColorAdjustments>(out colorAdjustments))
                    {
                        colorAdjustments.saturation.value = -100f; // -100 이 흑백효과 
                    }
                }
            }

            PlayerMovement.instance.IsPlayerEnable = true;
            isRoutine = false;
            yield return null;
        }

        public override IEnumerator LoadEnvironment()
        {
            yield return envRef.InstantiateAsync();

            
        }

    }
}
