using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JJH;
using Jc;
using System;
using UnityEngine.XR.Interaction.Toolkit;

namespace JJH
{
    public class GearManager : PaintRewardPuzzle
    {
        [Tooltip("불을 켜 줄 등대 ")]
        [SerializeField] private LightHouseHead lightHouse;
        [Tooltip("활성화 시켜 줄 버튼 패널")]
        [SerializeField] private LightPanelButton[] buttonPanels;

        [Tooltip("완성 시 재생될 톱니바퀴 움직이는 소리")]
        [SerializeField] public AudioClip gearRotationSound;

        [Tooltip("기어 소켓 저장")]
        [SerializeField] private GearSocket[] gearSockets;

        [Tooltip("기어 회전을 저장 시키기 위한 List ->실제 삽입 기어 add remove")]
        public List<GearObject> gearList;

        [Tooltip("삽입 되지 않는 장식 기어들의 회전을 위한 저장 list")]
        public List<DecoGearUpdate> decoGearList;

        [Tooltip("등대 퍼즐의 moon object")]
        [SerializeField] private GameObject moonPanel;

        [Tooltip("완성 상태로 bool 변수를 변경시켜서 Exit 안되게 해보자.")]
        [SerializeField] public bool notExitBool = false;

        [Tooltip("온 클리어 시 기어 빠짐 방지 변수")]
        public bool isOnClear = false;

        [Header("사운드 및 이펙트")]
        [Space(5)]

        [Tooltip("퍼즐 사운드 23")]
        [SerializeField] private int puzzleSound23 = 5200023;

        [Tooltip("퍼즐 사운드 24")]
        [SerializeField] private int puzzleSound24 = 5200024;

        [Tooltip("퍼즐 사운드 25")]
        [SerializeField] private int puzzleSound25 = 5200025;

        [Tooltip("연속 재생 시켜 줄 int형 배열")]
        private int[] sounds = new int[3];

        [Tooltip("퍼즐 완료 이펙트를 발동시킬 위치")]
        [SerializeField] private Transform clearPos;

        private void Awake()
        {
            clearPos.gameObject.SetActive(false);
        }
        private void Start()
        {
            sounds[0] = puzzleSound23;
            sounds[1] = puzzleSound24;
            sounds[2] = puzzleSound25;
        }

        // OnClear가 또 호출되도 사운드가 재생되지 않도록 해줘야한다. 
        public override void OnClearPuzzle()
        {
            base.OnClearPuzzle();
            GearClear();

            Manager.Sound.PlaySerialSFX(sounds);
            PlayParticle();
        }

        // 정답 판정 파티클 재생 
        public void PlayParticle()
        {
            StartCoroutine(ParticleRoutine());
        }

        private IEnumerator ParticleRoutine()
        {
            clearPos.gameObject.SetActive(true);
            yield return new WaitForSecondsRealtime(3f);
            clearPos.gameObject.SetActive(false);
            yield return null;
        }


        public void GearClear()
        {
            notExitBool = true;
            lightHouse.pillar_Of_Light.gameObject.SetActive(true);
            if (moonPanel != null)
            {
                moonPanel.gameObject.SetActive(true);
            }

            for (int i = 0; i < buttonPanels.Length; i++)
            {
                buttonPanels[i].enabled = true; // 버튼 켜주기. --> 등대의 버튼 들 . 
                buttonPanels[i].outlineOn();
            }

            StartCoroutine(DelayCoroutine());
        }

        // onClear 발동 전에 살짝 딜레이 주기 위한 코루틴 (track을 바로 풀어버리면 문제 생겨서 )
        private IEnumerator DelayCoroutine()
        {
            yield return new WaitForSeconds(0.7f);

            foreach (GearObject gear in gearList)
            {
                /*gear.RigidChange(); // 이거를 발동해서 완성 시켜도 안 만져지도록 하기. (기어 다시 뽑기 못하도록)
                gear.StartRotate();
                gear.OnNutActive();
                gear.trackRotation = false;*/
                gear.MyDestroy();

            }
            DecoGearRotate(); // 장식 기어들 회전 
        }

        public void DecoGearRotate()
        {
            foreach (var gear in decoGearList)
            {
                gear.RotateRoutine(); // 인수 없이 그냥 돌리고 --> 내부에서 direction 값 줘서 회전 시키자. 
            }

            foreach (var socketGear in gearSockets)
            {
                socketGear.OnGear();
            }
        }

    } 
}


