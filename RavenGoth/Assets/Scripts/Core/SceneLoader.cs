using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

/// <summary>
/// Singleton that handles async scene loading with a fade-to-black transition.
/// Persists across scenes via DontDestroyOnLoad.
/// </summary>
public class SceneLoader : MonoBehaviour
{
    public static SceneLoader Instance { get; private set; }

    [SerializeField] private CanvasGroup fadePanel;
    [SerializeField] private float fadeDuration = 0.5f;

    private bool _isLoading;

    private void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        // Auto-find fade panel if not assigned
        if (fadePanel == null)
            fadePanel = GetComponentInChildren<CanvasGroup>();

        // Start fully transparent and non-blocking
        if (fadePanel != null)
        {
            fadePanel.alpha = 0f;
            fadePanel.blocksRaycasts = false;
        }
    }

    public void LoadScene(string sceneName)
    {
        if (_isLoading) return;
        StartCoroutine(LoadRoutine(sceneName));
    }

    private IEnumerator LoadRoutine(string sceneName)
    {
        _isLoading = true;

        yield return StartCoroutine(Fade(1f));

        var op = SceneManager.LoadSceneAsync(sceneName);
        while (!op.isDone) yield return null;

        yield return StartCoroutine(Fade(0f));

        _isLoading = false;
    }

    private IEnumerator Fade(float targetAlpha)
    {
        if (fadePanel == null) yield break;

        float start = fadePanel.alpha;
        float elapsed = 0f;
        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            fadePanel.alpha = Mathf.Lerp(start, targetAlpha, elapsed / fadeDuration);
            yield return null;
        }
        fadePanel.alpha = targetAlpha;
        fadePanel.blocksRaycasts = targetAlpha > 0.5f;
    }
}
