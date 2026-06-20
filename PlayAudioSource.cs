using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class PlayAudioSource : MonoBehaviour
{

    AudioSource _audioSource;
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }
    public void PlayAudio()
    {
        StartCoroutine(Audio());
    }
    IEnumerator Audio()
    {
        _audioSource.Play();
        yield return null;
    }
}
