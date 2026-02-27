using UnityEngine;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    public Slider bgmSlider;
    public Slider sfxSlider;

    void Start()
    {
        float savedBGM = PlayerPrefs.GetFloat("BGMVolume", 1f);
        float savedSFX = PlayerPrefs.GetFloat("SFXVolume", 1f);

        bgmSlider.value = savedBGM;
        sfxSlider.value = savedSFX;

        ApplyVolumes(savedBGM, savedSFX);
    }

    public void OnBGMVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("BGMVolume", value);

        if (GameManager.Instance != null && GameManager.Instance.bgmAudioSource != null)
        {
            GameManager.Instance.bgmAudioSource.volume = value;
        }
    }

    public void OnSFXVolumeChanged(float value)
    {
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    private void ApplyVolumes(float bgm, float sfx)
    {
        if (GameManager.Instance != null && GameManager.Instance.bgmAudioSource != null)
        {
            GameManager.Instance.bgmAudioSource.volume = bgm;
        }
    }
}