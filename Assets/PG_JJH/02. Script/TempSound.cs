using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class TempSound : MonoBehaviour
{
    [SerializeField] AudioClip[] audioClips;
    [SerializeField] AudioClip startClips;

    AudioSource audioSource;

    Coroutine coroutine = null;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    private void Start()
    {
        audioSource.PlayOneShot(startClips);
        DD(audioClips);

    }


    public void DD(AudioClip [] audioClips)
    {
        coroutine = StartCoroutine(Play(audioClips));
    }

    private IEnumerator Play(AudioClip[] audioClips)
    {
        yield return new WaitForSeconds(5f);

        for(int i=0; i < audioClips.Length; i++)
        {
            audioSource.clip = audioClips[i];
            audioSource.Play();
            yield return new WaitUntil(() => !audioSource.isPlaying);

        }
    }

}
