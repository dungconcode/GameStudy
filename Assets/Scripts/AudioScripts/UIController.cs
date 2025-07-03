using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class UIController : MonoBehaviour
{
    public Slider _musicSlider, _sfxSlider;

    public void ToggleMusic()
    {
        AudioManager.instance.ToggleMusic();
    }

    public void ToggleSFX()
    {
        AudioManager.instance.ToggleSFX();
    }
    public void SetMusicVolume()
    {
        AudioManager.instance.musicSource.volume = _musicSlider.value;
    }
    public void SetSFXVolume()
    {
        AudioManager.instance.sfxSource.volume = _sfxSlider.value;
    }
}
