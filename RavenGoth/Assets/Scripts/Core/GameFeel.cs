using UnityEngine;
using System.Collections;

/// <summary>
/// Static game-feel utilities: camera shake, hit stop (time freeze), screen flash.
/// Convenience methods combine multiple effects for common events.
/// </summary>
public static class GameFeel
{
    // --- Camera Shake ---

    /// <summary>
    /// Shake the camera. Requires CameraController to have a Shake() method.
    /// </summary>
    public static void CameraShake(float intensity = 0.3f, float duration = 0.15f)
    {
        var cam = Object.FindFirstObjectByType<CameraController>();
        if (cam != null)
            cam.Shake(intensity, duration);
    }

    // --- Hit Stop (Time Freeze) ---

    private static Coroutine _hitStopRoutine;

    /// <summary>
    /// Brief time freeze for impact emphasis. Uses Time.timeScale.
    /// </summary>
    public static void HitStop(float duration = 0.05f, float timeScale = 0.05f)
    {
        // Need a MonoBehaviour runner — use the camera
        var cam = Object.FindFirstObjectByType<CameraController>();
        if (cam == null) return;

        if (_hitStopRoutine != null)
            cam.StopCoroutine(_hitStopRoutine);

        _hitStopRoutine = cam.StartCoroutine(HitStopRoutine(duration, timeScale));
    }

    private static IEnumerator HitStopRoutine(float duration, float timeScale)
    {
        Time.timeScale = timeScale;
        yield return new WaitForSecondsRealtime(duration);
        Time.timeScale = 1f;
        _hitStopRoutine = null;
    }

    // --- Screen Flash ---

    public static void FlashScreen(Color color, float duration = 0.15f, float alpha = 0.3f)
    {
        if (ScreenFlash.Instance != null)
            ScreenFlash.Instance.Flash(color, duration, alpha);
    }

    // --- Convenience Combos ---

    /// <summary>
    /// Player took damage: red flash + small shake.
    /// </summary>
    public static void OnPlayerHit()
    {
        FlashScreen(new Color(0.8f, 0.1f, 0.05f), 0.2f, 0.25f);
        CameraShake(0.15f, 0.12f);
    }

    /// <summary>
    /// Enemy killed: small shake + subtle hit stop.
    /// </summary>
    public static void OnEnemyKilled()
    {
        CameraShake(0.1f, 0.08f);
        HitStop(0.03f, 0.1f);
    }

    /// <summary>
    /// Big ability activated (ultimate): white flash + big shake + hit stop.
    /// </summary>
    public static void OnUltimateActivated()
    {
        FlashScreen(Color.white, 0.15f, 0.2f);
        CameraShake(0.4f, 0.25f);
        HitStop(0.08f, 0.02f);
    }

    /// <summary>
    /// Dash impact (OffensiveDash landing): medium shake + brief stop.
    /// </summary>
    public static void OnDashImpact()
    {
        CameraShake(0.25f, 0.15f);
        HitStop(0.04f, 0.05f);
    }

    /// <summary>
    /// Wave cleared: celebratory shake.
    /// </summary>
    public static void OnWaveCleared()
    {
        CameraShake(0.2f, 0.2f);
        FlashScreen(new Color(1f, 0.9f, 0.4f), 0.3f, 0.15f);
    }
}
