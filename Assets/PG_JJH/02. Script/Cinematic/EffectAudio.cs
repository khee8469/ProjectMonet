using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EffectAudio : MonoBehaviour
{
    [Tooltip("재생해 줄 오디오클립")]
    [SerializeField] private AudioClip audioClip;

    // 이펙트 생성되면 사운드 같이 나와주기
    private void OnEnable()
    {
        // 오디오 클립 등록 
    }

    // 꺼지면 오디오 재생 중지
    private void OnDisable()
    {
        
    }



}
