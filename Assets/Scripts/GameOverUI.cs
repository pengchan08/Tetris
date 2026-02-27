using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    public Text finalScoreText;

    public AudioClip gameOverClip;
    private AudioSource audioSource;
    
    void Start()
    {
        if (finalScoreText != null)
        {
            finalScoreText.text = $"Score: {GameManager.Instance.lastScore}";
        }
        
        audioSource = gameObject.AddComponent<AudioSource>();
        if (gameOverClip != null)
        {
            audioSource.PlayOneShot(gameOverClip);
        }
    }

    public void OnRestartButton()
    {
        GameManager.Instance.ResetState();
        SceneManager.LoadScene(1);
    }

    public void OnMainMenuButton()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
