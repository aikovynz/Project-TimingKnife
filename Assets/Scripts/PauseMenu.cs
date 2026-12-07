using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject pausePanel;
    public string homeSceneName = "MainMenu"; // ganti sesuai nama scene menumu

    void Start()
    {
        if (pausePanel != null) pausePanel.SetActive(false);
    }

    // Tombol gear
    public void OpenPause()
    {
        pausePanel.SetActive(true);
        Time.timeScale = 0f; // kayu, pisau, semuanya berhenti
    }

    // Tombol Play (lanjut)
    public void Resume()
    {
        pausePanel.SetActive(false);
        Time.timeScale = 1f;
    }

    // Tombol Repeat (ulang level)
    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Tombol Home
    public void Home()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(homeSceneName);
    }
}