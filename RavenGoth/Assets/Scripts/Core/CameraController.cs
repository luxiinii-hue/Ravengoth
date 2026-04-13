using UnityEngine;
using System.Collections;

/// <summary>
/// Smooth-follow camera for the gameplay scene.
/// Offsets toward the mouse cursor for "look-ahead" feel.
/// Supports screen shake and zoom pulse effects.
/// </summary>
public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private float lookAheadFactor = 0.2f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    // Shake state
    private float _shakeIntensity;
    private float _shakeDuration;
    private float _shakeElapsed;

    // Zoom pulse state
    private float _baseOrthoSize;
    private Camera _cam;

    private void Awake()
    {
        _cam = GetComponent<Camera>();
        if (_cam != null)
            _baseOrthoSize = _cam.orthographicSize;
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    /// <summary>
    /// Brief dramatic zoom-in then back out. Used for wave announcements.
    /// </summary>
    public void ZoomPulse(float zoomAmount = 0.5f, float duration = 0.6f)
    {
        if (_cam != null)
            StartCoroutine(ZoomPulseRoutine(zoomAmount, duration));
    }

    private IEnumerator ZoomPulseRoutine(float zoomAmount, float duration)
    {
        float halfDur = duration * 0.5f;
        float targetSize = _baseOrthoSize - zoomAmount;

        // Zoom in (ease-out)
        float elapsed = 0f;
        while (elapsed < halfDur)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / halfDur);
            float eased = 1f - (1f - t) * (1f - t);
            _cam.orthographicSize = Mathf.Lerp(_baseOrthoSize, targetSize, eased);
            yield return null;
        }

        // Zoom back out (ease-in)
        elapsed = 0f;
        while (elapsed < halfDur)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / halfDur);
            _cam.orthographicSize = Mathf.Lerp(targetSize, _baseOrthoSize, t * t);
            yield return null;
        }

        _cam.orthographicSize = _baseOrthoSize;
    }

    /// <summary>
    /// Start a screen shake with ease-out decay.
    /// </summary>
    public void Shake(float intensity, float duration)
    {
        // Only override if stronger than current shake
        if (intensity > _shakeIntensity * (1f - _shakeElapsed / Mathf.Max(_shakeDuration, 0.001f)))
        {
            _shakeIntensity = intensity;
            _shakeDuration = duration;
            _shakeElapsed = 0f;
        }
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;

        if (InputManager.Instance != null)
        {
            Vector3 aimWorld = InputManager.Instance.AimWorldPosition;
            Vector3 lookOffset = (aimWorld - target.position) * lookAheadFactor;
            lookOffset.z = 0f;
            desiredPos += lookOffset;
        }

        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);

        // Apply shake
        if (_shakeElapsed < _shakeDuration)
        {
            _shakeElapsed += Time.deltaTime;
            float t = Mathf.Clamp01(_shakeElapsed / _shakeDuration);
            // Ease-out: shake decays as it progresses
            float currentIntensity = _shakeIntensity * (1f - t * t);

            Vector2 shakeOffset = Random.insideUnitCircle * currentIntensity;
            transform.position += new Vector3(shakeOffset.x, shakeOffset.y, 0f);
        }
    }
}
