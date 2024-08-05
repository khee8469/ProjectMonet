using System.Collections.Generic;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    // 임시로 세팅 해둘게용 

    // 오디오 클립 딕셔너리
    private Dictionary<int, AudioClip> audioClipDic = new Dictionary<int, AudioClip>();

    // 오디오 소스 풀링
    // Bgm용 오디오 소스
    [SerializeField] private AudioSource bgmSource;

    // sfx용 오디오 소스
    [SerializeField] private AudioSource sfxSource;

    // 각 오디오 소스의 불륨 크기 조정용 
    public float BGMVolme { get { return bgmSource.volume; } set { bgmSource.volume = value; } }
    public float SFXVolme { get { return sfxSource.volume; } set { sfxSource.volume = value; } }


    // 딕셔너리에 매핑해둔 int값 ID로 사용 --> BGM 재생 
    // BGM은 loop로 재생한다. 
    public void PlayBGM(int id)
    {
        if(!CheckContains(id))
        {
            return;
        }

        // bgm 중복 재생 방지 
        if (bgmSource.isPlaying)
        {
            bgmSource.Stop();
        }
        bgmSource.clip = audioClipDic[id];
        bgmSource.loop = true; 
        bgmSource.Play();
    }

    // bgm 재생을 멈춰야 하는 경우 
    public void StopBGM(int id)
    {
        if(!CheckContains(id))
        {
            return;
        }

        if (bgmSource.isPlaying == false)
        {
            return;
        }

        bgmSource.Stop();
    }

    // True면 PlayOneShot 으로 이전 소리 중지 하지 않으면서 재생
    // False면 그냥 Play 및 이전 소리 재생 중지로 중복 재생 방지 
    // 기본값을 이전 소리 중지 하지 않는 true로 설정
    public void PlaySFX(int id, bool boolean = true)
    {
        if(!CheckContains(id))
        {
            return;
        }

        if (boolean == true) // 중복재생
        {
            sfxSource.PlayOneShot(audioClipDic[id]);

        }
        else // 중지 후 재생 
        {
            if (sfxSource.isPlaying)
            {
                sfxSource.Stop();
            }

            sfxSource.clip = audioClipDic[id];
            sfxSource.Play();
        }
    }
    // 효과음 재생 중지 
    public void StopSFX()
    {     
        if (sfxSource.isPlaying == false)
        {
            return;
        }
        sfxSource.Stop();
    }

    public bool CheckContains(int id)
    {
        if(!audioClipDic.ContainsKey(id))
        {
            Debug.Log("컨테인즈 아이디가 없습니다.");
            return false;
        }

        return true;
    }
}
