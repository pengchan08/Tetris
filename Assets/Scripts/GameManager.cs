using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public AudioSource bgmAudioSource;
    public AudioClip mainBGM;

    public int lastScore = 0;

    public GameObject optionsPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    void Start()
    {
        if (!PlayerPrefs.HasKey("BGMVolume")) PlayerPrefs.SetFloat("BGMVolume", 1f);
        if (!PlayerPrefs.HasKey("SFXVolume")) PlayerPrefs.SetFloat("SFXVolume", 1f);
        
        PlayBGM();
        optionsPanel.SetActive(false);
    }

    public void OpenOption()
    { 
        optionsPanel.SetActive(true);
    }

    public void CloseOption()
    {
        optionsPanel.SetActive(false);
    }

    public void PlayBGM()
    {
        if (bgmAudioSource != null && mainBGM != null)
        {
            float bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 1f);
            bgmAudioSource.volume = bgmVolume;
            bgmAudioSource.clip = mainBGM;
            bgmAudioSource.loop = true;
            bgmAudioSource.Play();
        }
    }

    public void StopBGM()
    {
        if (bgmAudioSource != null && bgmAudioSource.isPlaying)
        {
            bgmAudioSource.Stop();
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip != null && bgmAudioSource != null)
        {
            float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
            bgmAudioSource.PlayOneShot(clip, sfxVolume);
        }
    }
    
    public void StartGame()
    {
        SceneManager.LoadScene(1);
    }

    public void GameOver()
    {
        StopBGM();
    }
    
    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void ResetState()
    {
        lastScore = 0;
    }
}