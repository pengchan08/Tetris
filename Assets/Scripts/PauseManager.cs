using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public GameObject pauseUI;
    public AudioClip pauseClip;
    public AudioClip unpauseClip;

    public AudioSource audioSource;
    private bool isPaused = false;
    
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        pauseUI.SetActive(false);
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        isPaused = true;
        Time.timeScale = 0f;
        pauseUI.SetActive(true);
        PlaySound(pauseClip);
    }

    public void ResumeGame()
    {
        isPaused = false;
        Time.timeScale = 1f;
        pauseUI.SetActive(false);
        PlaySound(unpauseClip);
    }

    // UI 버튼에서 연결할 수 있는 함수
    public void OnClosePauseButton()
    {
        ResumeGame();
    }
    
    private void PlaySound(AudioClip clip)
    {
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip, sfxVolume);
        }
    }
}
