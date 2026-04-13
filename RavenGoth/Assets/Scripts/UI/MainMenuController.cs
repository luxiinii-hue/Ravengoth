using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// Main menu / title screen controller.
/// Shows game title, Play and Quit buttons.
/// </summary>
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private Button playButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private CanvasGroup menuGroup;

    private void Awake()
    {
        if (playButton != null)
            playButton.onClick.AddListener(OnPlayClicked);
        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitClicked);

        // Animate title
        if (menuGroup != null)
        {
            menuGroup.alpha = 0f;
            StartCoroutine(FadeIn());
        }
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.SetState(GameManager.GameState.MainMenu);

        // Play menu music
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null
            && AudioManager.Instance.Data.menuMusic != null)
        {
            AudioManager.Instance.PlayBGM(AudioManager.Instance.Data.menuMusic);
        }
    }

    private System.Collections.IEnumerator FadeIn()
    {
        yield return new WaitForSeconds(0.3f);
        float elapsed = 0f;
        float duration = 0.8f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            if (menuGroup != null)
                menuGroup.alpha = Mathf.Clamp01(elapsed / duration);
            yield return null;
        }
    }

    private void OnPlayClicked()
    {
        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene("Camp");
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene("Camp");
    }

    private void OnQuitClicked()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
