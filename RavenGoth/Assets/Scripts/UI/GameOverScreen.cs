using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Death/game over screen. Shows wave reached, gold earned, then returns to camp.
/// Activated when CharacterBase.OnDeath fires.
/// </summary>
public class GameOverScreen : MonoBehaviour
{
    [SerializeField] private GameObject gameOverPanel;
    [SerializeField] private TextMeshProUGUI titleText;
    [SerializeField] private TextMeshProUGUI waveText;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private Button returnButton;
    [SerializeField] private CanvasGroup panelGroup;

    [Header("Timing")]
    [SerializeField] private float showDelay = 1.5f;
    [SerializeField] private float fadeInDuration = 0.5f;

    private void Awake()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (returnButton != null)
            returnButton.onClick.AddListener(ReturnToCamp);
    }

    /// <summary>
    /// Call this when the player dies. Pass wave count for display.
    /// </summary>
    public void Show(int wavesReached, int goldEarned)
    {
        StartCoroutine(ShowRoutine(wavesReached, goldEarned));
    }

    private IEnumerator ShowRoutine(int waves, int gold)
    {
        // Delay before showing — let death animation play
        yield return new WaitForSeconds(showDelay);

        if (waveText != null)
            waveText.text = $"Waves Survived: {waves}";
        if (goldText != null)
            goldText.text = $"Gold Earned: {gold}";
        if (titleText != null)
            titleText.text = "You Have Fallen";

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Fade in
        if (panelGroup != null)
        {
            panelGroup.alpha = 0f;
            float elapsed = 0f;
            while (elapsed < fadeInDuration)
            {
                elapsed += Time.unscaledDeltaTime;
                panelGroup.alpha = Mathf.Clamp01(elapsed / fadeInDuration);
                yield return null;
            }
            panelGroup.alpha = 1f;
        }
    }

    private void ReturnToCamp()
    {
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (AudioManager.Instance != null)
            AudioManager.Instance.StopBGM();

        if (SceneLoader.Instance != null)
            SceneLoader.Instance.LoadScene("Camp");
        else
            UnityEngine.SceneManagement.SceneManager.LoadScene("Camp");
    }
}
