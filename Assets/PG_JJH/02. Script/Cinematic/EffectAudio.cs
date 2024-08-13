using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using JJH;

namespace JJH
{
    public class EffectAudio : MonoBehaviour
    {
        // 시네마틱의 이펙트가 재생해 줄 오디오 클립

        [Tooltip("오디오")]
        AudioSource auidoSource;

        [Tooltip("오디오 클립")]
        [SerializeField] private AudioClip clip;

        // 이펙트 생성되면 사운드 같이 나와주기

        private void Awake()
        {
            auidoSource = GetComponent<AudioSource>();  
        }
        private void OnEnable()
        {
            auidoSource.loop = false; // Loop 하면 안됨. 
            auidoSource.PlayOneShot(clip);
        }

        // 꺼지면 오디오 재생 중지
        private void OnDisable()
        {
            
        }
    }

}
