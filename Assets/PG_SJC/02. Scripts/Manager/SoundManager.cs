using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundManager : Singleton<SoundManager>
{
    [SerializeField]
    private List<string> resourceMaps;

    // 오디오 클립 딕셔너리
    private Dictionary<int, AudioClip> audioClipDic = new Dictionary<int, AudioClip>();

    // 오디오 소스 풀링 --> bgm은 어차피 하나 / sfx용 풀링 
    [Tooltip("오디오 소스 할당")]
    [SerializeField]
    private List<AudioSource> sfxSources;

    [Tooltip("풀링 할 오디오소스의 개수")]
    [SerializeField] private int sfxCount = 4;

    // Bgm용 오디오 소스
    [SerializeField] private AudioSource bgmSource;

    // 각 오디오 소스의 불륨 크기 조정용 
    public float BGMVolme { get { return bgmSource.volume; } set { bgmSource.volume = value; } }
    public float SFXVolme
    {
        get
        {
            if (sfxCount > 0)
            {
                return sfxSources[0].volume;
            }
            return 0f;
        }
        set
        {
            foreach (AudioSource sfxsource in sfxSources)
            {
                sfxsource.volume = value;
            }
        }
    }

    protected override void Awake()
    {
        base.Awake();
        resourceMaps = new List<string>
        {
            "sounds/bgm",
            "sounds/system_soundeffect",
            "sounds/puzzle_soundeffect",
            "sounds/door_soundeffect"
        };
        LoadSoundResources();
    }

    private void LoadSoundResources()
    {
        // id 매핑 값
        const int baseNum = 5000000;    // 기준 id 값
        const int partNum = 100000;     // 파트별 id 값

        for(int i =0; i<resourceMaps.Count; i++)
        {
            AudioClip[] clips = Resources.LoadAll<AudioClip>(resourceMaps[i]);

            int tempNum = baseNum + partNum * i;
            for(int j =0; j<clips.Length; j++)
            {
                int id = -1;
                if (int.TryParse(clips[j].name, out id))
                {
                    audioClipDic.Add(int.Parse(clips[j].name), clips[j]);
                }
                else
                    Debug.Log($"error : {id}, {clips[j]}");
            }
        }
    }


    // 딕셔너리에 매핑해둔 int값 ID로 사용 --> BGM 재생 
    // BGM은 loop로 재생한다. 
    public void PlayBGM(int id)
    {
        if (!CheckContains(id))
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
    public void StopBGM()
    {
        if (bgmSource.isPlaying == false)
        {
            return;
        }

        bgmSource.Stop();
    }

    // True면 PlayOneShot 으로 이전 소리 중지 하지 않으면서 재생
    // False면 그냥 Play 및 이전 소리 재생 중지로 중복 재생 방지 
    // 기본값을 이전 소리 중지 하지 않는 true로 설정
    // 아니 근대 풀링하면 이거 제대로 중지하고 진행되는게 맞나 -> 이전꺼 중지할꺼면 foreach 돌아서 중지해야할텐데
    public void PlaySFX(int id, bool playOneShot = true)
    {
        Debug.Log($"PlaySfx -> {id} + {audioClipDic[id]}");
        if (!CheckContains(id))
        {
            return;
        }
        if (playOneShot == true) // 중복재생
        {
            AudioSource availableSource = GetAvailableSFXSource();
            availableSource.PlayOneShot(audioClipDic[id]);

        }
        else // 재생중인 해당 id값을 가진 audio의 실행을 중지하고 같은 id를 재생해준다.
        {
            //StopAllSFX();

            StopSFXDistinct(id);
            AudioSource availableSource = GetAvailableSFXSource();
            availableSource.clip = audioClipDic[id];
            availableSource.Play();
        }
    }

    // 만약 연속적으로 같은 소리가 나야할 때 소리가 겹치면 안될 때 사용할 효과음 재생 
    // 해당 효과음이 완전히 끝날 때 까지 대기한 후 다시 재생함. 
    //  ex) 돌림판 돌릴 시 연속적으로 소리가 나는 상황을 방지함. ++ 붓을 칠할때의 연속적인 소리 발생 방지 
    public void PlayContinousSFX(int id)
    {
        Debug.Log($"PlayConti -> {id}  + {audioClipDic[id]}");
        if (!CheckContains(id))
        {
            return;
        }

        foreach (AudioSource source in sfxSources)
        {
            if (source.isPlaying && source.clip == audioClipDic[id])
            {
                return;
            }
        }

        AudioSource availableSource = GetAvailableSFXSource();
        availableSource.clip = audioClipDic[id];
        availableSource.Play();
    }

    // 만약 퍼즐 클리어 등으로 한 번에 여러개의 소리가 나는 경우에는
    // 특히 퍼즐 클리어 시 
    // 퍼즐 클리어 사운드는 puzzleManager에서 
    // 그 이후의 사운드를 연속적으로 재생

    Coroutine coroutine = null;

    public void PlaySerialSFX(int[] ids)
    {
        coroutine = StartCoroutine(SerialSFXPlay(ids));
    }

    // 서보운이 입증해준 연속 재생 기능 별 5개 ☆☆☆☆☆
    private IEnumerator SerialSFXPlay(int[] ids)
    {
        // 퍼즐 완료 사운드 재생 기다리는 4초 

        

        yield return new WaitForSeconds(4f);

        for (int i = 0; i < ids.Length; i++)
        {
            Debug.Log($"SeirlSFX -> {ids[i]} + {audioClipDic[ids[i]]}");

            if (!CheckContains(ids[i]))
            {
                yield break;
            }

            AudioSource availableSource = GetAvailableSFXSource();
            availableSource.clip = audioClipDic[ids[i]];
            availableSource.Play();
            yield return new WaitUntil(() => !availableSource.isPlaying);
        }
    }
    // 효과음 재생 중지 -> 모든 효과음이 재생 중지된다. 
    public void StopSFX()
    {
        foreach (var sfxSource in sfxSources)
        {
            if (sfxSource.isPlaying)
            {
                sfxSource.Stop();
            }
        }
    }
    // 해당하는 자신의 sfx만 종료 시켜 줄 때 
    public void StopSFXDistinct(int id)
    {
        if (!CheckContains(id))
        {
            return;
        }

        foreach (var sfxSource in sfxSources)
        {
            if (sfxSource.isPlaying && sfxSource.clip == audioClipDic[id])
            {
                sfxSource.Stop();
            }
        }
    }

    public bool CheckContains(int id)
    {
        if (!audioClipDic.ContainsKey(id))
        {
            Debug.Log("할당된 사운드 아이디가 없습니다.");
            return false;
        }

        return true;
    }

    // 현재 재생중인 오디오 소스
    private AudioSource GetAvailableSFXSource()
    {
        foreach (var source in sfxSources)
        {
            if (!source.isPlaying)
            {
                return source;
            }
        }

        // 만약 숫자가 부족하면 오디오 소스 추가 
        AudioSource newSource = gameObject.AddComponent<AudioSource>();
        sfxSources.Add(newSource);
        return newSource;
    }

    // 현재 재생중인 모든 sfx를 재생중지한다. 
    private void StopAllSFX()
    {
        foreach (var sfxSource in sfxSources)
        {
            if (sfxSource.isPlaying)
            {
                sfxSource.Stop();
            }
        }
    }


}
