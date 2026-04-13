using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;

/// <summary>
/// Pause menu: ESC toggles pause. Shows resume, settings, quit buttons.
/// Pauses game via Time.timeScale.
/// </summary>
public class PauseMenu : MonoBehaviour
{
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private Button resumeButton;
    [SerializeField] private Button quitButton;

    private bool _isPaused;

    private void Awake()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (resumeButton != null)
            resumeButton.onClick.AddListener(Resume);
        if (quitButton != null)
            quitButton.onClick.AddListener(QuitToMenu);
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            if (_isPaused)
                Resume();
            else
                Pause();
        }
    }

    public void Pause()
    {
        _isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null)
            pausePanel.SetActive(true);

        if (GameManager.Instance != null)
            GameManager.Instance.SetState(GameManager.GameState.Paused);
    }

    public void Resume()
    {
        _isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (GameManager.Instance != null)
            GameManager.Instance.SetState(GameManager.GameState.Gameplay);
    }

    private void QuitToMenu()
    {
        Time.timeScale = 1f;
        _isPaused = false;

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopBGM();

        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene("Camp");
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene("Camp");
    }

    private void OnDestroy()
    {
        // Ensure time is restored if scene changes while paused
        Time.timeScale = 1f;
    }
}
