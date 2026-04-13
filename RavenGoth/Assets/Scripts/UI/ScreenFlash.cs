using UnityEngine;
using UnityEngine.UI;
using System.Collections;

/// <summary>
/// Full-screen UI Image overlay for damage flash, ability activation flash, etc.
/// Also handles low-health pulsing vignette for danger feel.
/// Singleton — expected to be on a Canvas that covers the whole screen.
/// </summary>
public class ScreenFlash : MonoBehaviour
{
    public static ScreenFlash Instance { get; private set; }

    [SerializeField] private Image flashImage;
    [SerializeField] private Image vignetteImage;

    [Header("Low Health Vignette")]
    [SerializeField] private float lowHealthThreshold = 0.3f;
    [SerializeField] private float vignettePulseSpeed = 3f;

    private Coroutine _flashRoutine;
    private bool _lowHealthActive;
    private float _vignetteTimer;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        if (flashImage != null)
        {
            var c = flashImage.color;
            c.a = 0f;
            flashImage.color = c;
            flashImage.raycastTarget = false;
        }

        if (vignetteImage != null)
        {
            var c = vignetteImage.color;
            c.a = 0f;
            vignetteImage.color = c;
            vignetteImage.raycastTarget = false;
        }
    }

    private void Update()
    {
        UpdateVignette();
    }

    /// <summary>
    /// Call each frame with current health ratio (0-1) to control the low-health vignette.
    /// </summary>
    public void SetHealthRatio(float ratio)
    {
        _lowHealthActive = ratio > 0f && ratio < lowHealthThreshold;
    }

    private void UpdateVignette()
    {
        if (vignetteImage == null) return;

        if (_lowHealthActive)
        {
            _vignetteTimer += Time.deltaTime * vignettePulseSpeed;
            float pulse = (Mathf.Sin(_vignetteTimer) + 1f) * 0.5f; // 0 to 1
            float alpha = Mathf.Lerp(0.1f, 0.35f, pulse);
            vignetteImage.color = new Color(0.6f, 0f, 0f, alpha);
        }
        else
        {
            // Fade out smoothly
            if (vignetteImage.color.a > 0.01f)
            {
                var c = vignetteImage.color;
                c.a = Mathf.Lerp(c.a, 0f, Time.deltaTime * 5f);
                vignetteImage.color = c;
            }
        }
    }

    /// <summary>
    /// Flash the screen with a color that fades out over duration.
    /// </summary>
    public void Flash(Color color, float duration = 0.15f, float startAlpha = 0.3f)
    {
        if (flashImage == null) return;

        if (_flashRoutine != null)
            StopCoroutine(_flashRoutine);
        _flashRoutine = StartCoroutine(FlashRoutine(color, duration, startAlpha));
    }

    /// <summary>
    /// Quick red flash for player damage.
    /// </summary>
    public void DamageFlash()
    {
        Flash(new Color(0.8f, 0.1f, 0.05f), 0.2f, 0.25f);
    }

    /// <summary>
    /// Quick white flash for ability activation.
    /// </summary>
    public void AbilityFlash()
    {
        Flash(Color.white, 0.1f, 0.15f);
    }

    private IEnumerator FlashRoutine(Color color, float duration, float startAlpha)
    {
        color.a = startAlpha;
        flashImage.color = color;

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            color.a = Mathf.Lerp(startAlpha, 0f, t * t); // ease-in fade
            flashImage.color = color;
            yield return null;
        }

        color.a = 0f;
        flashImage.color = color;
    }
}
