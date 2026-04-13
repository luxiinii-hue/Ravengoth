using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

/// <summary>
/// Shows wave number and plays announcement banner when a new wave starts.
/// Banner slides in, holds, then fades out.
/// </summary>
public class WaveIndicator : MonoBehaviour
{
    [Header("Persistent Display")]
    [SerializeField] private TextMeshProUGUI waveNumberText;

    [Header("Announcement Banner")]
    [SerializeField] private CanvasGroup bannerGroup;
    [SerializeField] private TextMeshProUGUI bannerText;
    [SerializeField] private RectTransform bannerRect;

    [Header("Timing")]
    [SerializeField] private float slideInDuration = 0.3f;
    [SerializeField] private float holdDuration = 1.5f;
    [SerializeField] private float fadeOutDuration = 0.5f;

    private Coroutine _bannerRoutine;

    public void ShowWave(int waveNumber)
    {
        if (waveNumberText != null)
            waveNumberText.text = $"Wave {waveNumber}";

        if (bannerText != null)
            bannerText.text = $"— Wave {waveNumber} —";

        if (_bannerRoutine != null)
            StopCoroutine(_bannerRoutine);
        _bannerRoutine = StartCoroutine(BannerAnimation());
    }

    public void ShowAllWavesCleared()
    {
        if (bannerText != null)
            bannerText.text = "— All Waves Cleared! —";

        if (_bannerRoutine != null)
            StopCoroutine(_bannerRoutine);
        _bannerRoutine = StartCoroutine(BannerAnimation());
    }

    private IEnumerator BannerAnimation()
    {
        if (bannerGroup == null) yield break;

        // Initial state: invisible, offset up
        bannerGroup.alpha = 0f;
        Vector2 startPos = Vector2.zero;
        Vector2 offscreenPos = new Vector2(0f, 60f);

        if (bannerRect != null)
            bannerRect.anchoredPosition = offscreenPos;

        // Slide in + fade in
        float elapsed = 0f;
        while (elapsed < slideInDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / slideInDuration);
            float eased = 1f - (1f - t) * (1f - t); // ease-out

            bannerGroup.alpha = t;
            if (bannerRect != null)
                bannerRect.anchoredPosition = Vector2.Lerp(offscreenPos, startPos, eased);
            yield return null;
        }

        bannerGroup.alpha = 1f;
        if (bannerRect != null)
            bannerRect.anchoredPosition = startPos;

        // Hold
        yield return new WaitForSecondsRealtime(holdDuration);

        // Fade out
        elapsed = 0f;
        while (elapsed < fadeOutDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            bannerGroup.alpha = 1f - Mathf.Clamp01(elapsed / fadeOutDuration);
            yield return null;
        }

        bannerGroup.alpha = 0f;
    }
}
