using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JJH;

namespace JJH
{
    public class EffectAudio : MonoBehaviour
    {
        // 시네마틱의 이펙트가 재생해 줄 오디오 클립

        [Tooltip("오디오 클립")]
        [SerializeField] private int soundiD;

        // 이펙트 생성되면 사운드 같이 나와주기
        private void OnEnable()
        {
            Manager.Sound.PlaySFX(soundiD);
        }

        // 꺼지면 오디오 재생 중지
        private void OnDisable()
        {
            Manager.Sound.StopSFXDistinct(soundiD);
        }
    }

}
