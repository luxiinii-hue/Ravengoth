using UnityEngine;

/// <summary>
/// Generic animated sprite effect. Cycles through frames at configurable FPS.
/// Spawns at a position, plays once (or loops), auto-destroys when done.
/// Use AbilityVFX.Spawn() for quick one-shot effects.
/// </summary>
public class AbilityVFX : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 12f;
    [SerializeField] private bool loop;
    [SerializeField] private bool followParent = true;
    [SerializeField] private float scale = 1f;
    [SerializeField] private int sortingOrder = 5;
    [SerializeField] private Color tint = Color.white;

    private SpriteRenderer _sr;
    private float _frameTimer;
    private int _currentFrame;

    private void Awake()
    {
        _sr = GetComponent<SpriteRenderer>();
        if (_sr == null)
            _sr = gameObject.AddComponent<SpriteRenderer>();

        _sr.sortingOrder = sortingOrder;
        _sr.color = tint;
        transform.localScale = Vector3.one * scale;
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0) return;

        _frameTimer += Time.deltaTime;
        float frameDuration = 1f / framesPerSecond;

        if (_frameTimer >= frameDuration)
        {
            _frameTimer -= frameDuration;
            _currentFrame++;

            if (_currentFrame >= frames.Length)
            {
                if (loop)
                {
                    _currentFrame = 0;
                }
                else
                {
                    Destroy(gameObject);
                    return;
                }
            }

            _sr.sprite = frames[_currentFrame];
        }
    }

    /// <summary>
    /// Quick one-shot: create an animated sprite effect at a position.
    /// </summary>
    public static AbilityVFX Spawn(Sprite[] frames, Vector3 position, float fps = 12f,
        float scale = 1f, Transform parent = null, bool loop = false, int sortingOrder = 5)
    {
        if (frames == null || frames.Length == 0) return null;

        var obj = new GameObject("VFX_" + frames[0].name);
        obj.transform.position = position;
        if (parent != null) obj.transform.SetParent(parent);

        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = frames[0];
        sr.sortingOrder = sortingOrder;

        var vfx = obj.AddComponent<AbilityVFX>();
        vfx.frames = frames;
        vfx.framesPerSecond = fps;
        vfx.loop = loop;
        vfx.scale = scale;
        vfx.sortingOrder = sortingOrder;
        vfx._sr = sr;

        obj.transform.localScale = Vector3.one * scale;
        return vfx;
    }

    /// <summary>
    /// Spawn a single-sprite flash effect that fades over duration.
    /// </summary>
    public static void SpawnFlash(Sprite sprite, Vector3 position, float duration = 0.3f,
        float scale = 1f, Color? color = null, int sortingOrder = 5)
    {
        if (sprite == null) return;

        var obj = new GameObject("Flash_" + sprite.name);
        obj.transform.position = position;
        obj.transform.localScale = Vector3.one * scale;

        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;
        sr.color = color ?? Color.white;

        var fader = obj.AddComponent<SpriteFader>();
        fader.Init(duration);
    }

    /// <summary>
    /// Spawn a single-sprite flash that scales up and fades (expanding ring/burst).
    /// </summary>
    public static void SpawnExpandingFlash(Sprite sprite, Vector3 position,
        float startScale = 0.5f, float endScale = 3f, float duration = 0.4f,
        Color? color = null, int sortingOrder = 5)
    {
        if (sprite == null) return;

        var obj = new GameObject("Expand_" + sprite.name);
        obj.transform.position = position;
        obj.transform.localScale = Vector3.one * startScale;

        var sr = obj.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = sortingOrder;
        sr.color = color ?? Color.white;

        var scaler = obj.AddComponent<SpriteScaleFade>();
        scaler.Init(startScale, endScale, duration);
    }
}

/// <summary>
/// Helper: fades a SpriteRenderer from current alpha to 0 over duration, then destroys.
/// </summary>
public class SpriteFader : MonoBehaviour
{
    private SpriteRenderer _sr;
    private float _duration;
    private float _elapsed;
    private Color _startColor;

    public void Init(float duration)
    {
        _sr = GetComponent<SpriteRenderer>();
        _startColor = _sr.color;
        _duration = duration;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _duration);

        var c = _startColor;
        c.a = Mathf.Lerp(_startColor.a, 0f, t);
        _sr.color = c;

        if (t >= 1f) Destroy(gameObject);
    }
}

/// <summary>
/// Helper: scales up and fades a SpriteRenderer simultaneously, then destroys.
/// </summary>
public class SpriteScaleFade : MonoBehaviour
{
    private SpriteRenderer _sr;
    private float _startScale;
    private float _endScale;
    private float _duration;
    private float _elapsed;
    private Color _startColor;

    public void Init(float startScale, float endScale, float duration)
    {
        _sr = GetComponent<SpriteRenderer>();
        _startColor = _sr.color;
        _startScale = startScale;
        _endScale = endScale;
        _duration = duration;
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _duration);

        // Ease-out scale
        float easedT = 1f - (1f - t) * (1f - t);
        float s = Mathf.Lerp(_startScale, _endScale, easedT);
        transform.localScale = Vector3.one * s;

        // Linear fade
        var c = _startColor;
        c.a = Mathf.Lerp(_startColor.a, 0f, t);
        _sr.color = c;

        if (t >= 1f) Destroy(gameObject);
    }
}
