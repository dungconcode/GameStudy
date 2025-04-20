using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio Sounds")]
    [SerializeField] private AudioSource musicAudio;
    public AudioSource SFXaudio;

    [Header("AudioCLip")]
    public AudioClip backGround;
    public AudioClip touch;
    public AudioClip win;
    public AudioClip timeReduce;
    //public AudioClip mouthSpeak;

    private void Start()
    {
        musicAudio.clip = backGround;
        musicAudio.Play();
    }

    public void PlayTouch(AudioClip clip)
    {
        SFXaudio.PlayOneShot(clip);
    }
}
