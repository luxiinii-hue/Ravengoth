using UnityEngine;
using System.Collections;

/// <summary>
/// Spawns fading copies of the player sprite during a dash.
/// Attach to the player character. Call StartTrail/StopTrail from dash abilities.
/// </summary>
public class DashAfterimage : MonoBehaviour
{
    [SerializeField] private float spawnInterval = 0.03f;
    [SerializeField] private float imageFadeTime = 0.25f;
    [SerializeField] private float imageStartAlpha = 0.5f;
    [SerializeField] private Color tintColor = new Color(0.6f, 0.3f, 1f, 1f); // ghostly purple

    private SpriteRenderer _sourceSR;
    private bool _isTrailing;

    private void Awake()
    {
        _sourceSR = GetComponentInChildren<SpriteRenderer>();
    }

    public void StartTrail()
    {
        if (_isTrailing) return;
        _isTrailing = true;
        StartCoroutine(TrailRoutine());
    }

    public void StopTrail()
    {
        _isTrailing = false;
    }

    private IEnumerator TrailRoutine()
    {
        while (_isTrailing)
        {
            SpawnImage();
            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void SpawnImage()
    {
        if (_sourceSR == null || _sourceSR.sprite == null) return;

        var ghost = new GameObject("Afterimage");
        ghost.transform.position = transform.position;
        ghost.transform.localScale = transform.localScale;

        var sr = ghost.AddComponent<SpriteRenderer>();
        sr.sprite = _sourceSR.sprite;
        sr.flipX = _sourceSR.flipX;
        sr.sortingOrder = _sourceSR.sortingOrder - 1;

        Color c = tintColor;
        c.a = imageStartAlpha;
        sr.color = c;

        // Fade and destroy
        var fader = ghost.AddComponent<AfterimagesFader>();
        fader.Init(imageFadeTime, c);
    }
}

/// <summary>
/// Fades an afterimage sprite from start alpha to 0, then destroys.
/// </summary>
public class AfterimagesFader : MonoBehaviour
{
    private SpriteRenderer _sr;
    private float _duration;
    private float _elapsed;
    private Color _startColor;

    public void Init(float duration, Color startColor)
    {
        _sr = GetComponent<SpriteRenderer>();
        _duration = duration;
        _startColor = startColor;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _duration);

        var c = _startColor;
        c.a = Mathf.Lerp(_startColor.a, 0f, t);
        _sr.color = c;

        // Slight scale down for extra feel
        transform.localScale *= (1f - Time.deltaTime * 0.8f);

        if (t >= 1f) Destroy(gameObject);
    }
}
