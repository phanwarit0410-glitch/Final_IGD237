
using UnityEngine;

public class PauseController : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;

    private void Start()
    {
        BreakfastAudio.EnsureRunning();
        Time.timeScale = 1f;
        pausePanel.SetActive(false);
        PauseMenuPresentation.Decorate(pausePanel);
    }

    public void Pause()
    {
        if (Time.timeScale <= 0f) return;

        pausePanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Resume()
    {
        if (!pausePanel.activeSelf) return;

        Time.timeScale = 1f;
        pausePanel.SetActive(false);
    }

    public void Restart()
    {
        GameManager.LoadScene("Gameplay");
    }

    public void MainMenu()
    {
        GameManager.LoadScene("MainMenu");
    }
}
