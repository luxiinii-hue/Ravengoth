using UnityEngine;

/// <summary>
/// Spawns floating ambient particles (dust motes, embers) that drift across the gameplay area.
/// Creates atmospheric depth. Attach to the camera or a persistent scene object.
/// </summary>
public class AmbientParticles : MonoBehaviour
{
    [Header("Spawning")]
    [SerializeField] private int maxParticles = 30;
    [SerializeField] private float spawnRadius = 12f;
    [SerializeField] private float spawnInterval = 0.3f;

    [Header("Particle Behavior")]
    [SerializeField] private float minSpeed = 0.3f;
    [SerializeField] private float maxSpeed = 1.2f;
    [SerializeField] private float minLifetime = 3f;
    [SerializeField] private float maxLifetime = 6f;
    [SerializeField] private float minScale = 0.03f;
    [SerializeField] private float maxScale = 0.08f;

    [Header("Appearance")]
    [SerializeField] private Color particleColor = new Color(1f, 0.95f, 0.8f, 0.3f);
    [SerializeField] private Sprite particleSprite;

    private int _activeCount;
    private float _spawnTimer;
    private Transform _cameraTransform;

    private void Start()
    {
        _cameraTransform = Camera.main != null ? Camera.main.transform : transform;
    }

    private void Update()
    {
        if (_activeCount >= maxParticles) return;

        _spawnTimer += Time.deltaTime;
        if (_spawnTimer >= spawnInterval)
        {
            _spawnTimer -= spawnInterval;
            SpawnParticle();
        }
    }

    private void SpawnParticle()
    {
        Vector3 center = _cameraTransform != null ? _cameraTransform.position : transform.position;
        center.z = 0f;

        Vector2 offset = Random.insideUnitCircle * spawnRadius;
        Vector3 spawnPos = center + new Vector3(offset.x, offset.y, 0f);

        var obj = new GameObject("AmbientMote");
        obj.transform.position = spawnPos;

        float scale = Random.Range(minScale, maxScale);
        obj.transform.localScale = Vector3.one * scale;

        var sr = obj.AddComponent<SpriteRenderer>();
        if (particleSprite != null)
        {
            sr.sprite = particleSprite;
        }
        else
        {
            // Fallback: create a simple white square sprite
            sr.sprite = CreateDefaultSprite();
        }
        sr.sortingOrder = 15;
        sr.color = particleColor;

        var mover = obj.AddComponent<AmbientMote>();
        float speed = Random.Range(minSpeed, maxSpeed);
        float lifetime = Random.Range(minLifetime, maxLifetime);
        Vector2 driftDir = Random.insideUnitCircle.normalized;
        // Add slight upward bias for rising dust/ember feel
        driftDir.y += 0.3f;
        driftDir = driftDir.normalized;

        mover.Init(driftDir, speed, lifetime, this);
        _activeCount++;
    }

    public void OnParticleDestroyed()
    {
        _activeCount = Mathf.Max(0, _activeCount - 1);
    }

    private static Sprite _defaultSprite;
    private static Sprite CreateDefaultSprite()
    {
        if (_defaultSprite != null) return _defaultSprite;
        var tex = new Texture2D(4, 4);
        Color[] pixels = new Color[16];
        for (int i = 0; i < 16; i++) pixels[i] = Color.white;
        tex.SetPixels(pixels);
        tex.Apply();
        _defaultSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), Vector2.one * 0.5f, 4f);
        return _defaultSprite;
    }
}

/// <summary>
/// Individual ambient particle: drifts in a direction with gentle sine wave wobble,
/// fades in then out over its lifetime.
/// </summary>
public class AmbientMote : MonoBehaviour
{
    private Vector2 _direction;
    private float _speed;
    private float _lifetime;
    private float _elapsed;
    private SpriteRenderer _sr;
    private Color _baseColor;
    private AmbientParticles _owner;
    private float _wobbleOffset;
    private float _wobbleSpeed;
    private Vector3 _baseScale;
    private float _maxAlpha;

    public void Init(Vector2 direction, float speed, float lifetime, AmbientParticles owner)
    {
        _direction = direction;
        _speed = speed;
        _lifetime = lifetime;
        _owner = owner;
        _sr = GetComponent<SpriteRenderer>();
        _baseColor = _sr.color;
        _maxAlpha = _baseColor.a;
        _baseScale = transform.localScale;
        _wobbleOffset = Random.Range(0f, Mathf.PI * 2f);
        _wobbleSpeed = Random.Range(1f, 3f);

        // Start invisible
        _sr.color = new Color(_baseColor.r, _baseColor.g, _baseColor.b, 0f);
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _lifetime);

        // Drift movement with sine wobble perpendicular to direction
        Vector2 perpendicular = new Vector2(-_direction.y, _direction.x);
        float wobble = Mathf.Sin((_elapsed + _wobbleOffset) * _wobbleSpeed) * 0.3f;
        Vector2 velocity = _direction * _speed + perpendicular * wobble;

        transform.position += (Vector3)(velocity * Time.deltaTime);

        // Fade: in during first 20%, full alpha in middle, out during last 30%
        float alpha;
        if (t < 0.2f)
            alpha = t / 0.2f; // fade in
        else if (t > 0.7f)
            alpha = 1f - (t - 0.7f) / 0.3f; // fade out
        else
            alpha = 1f; // full

        var c = _baseColor;
        c.a = alpha * _maxAlpha;
        _sr.color = c;

        // Gentle breathing scale variation
        float scaleVar = 1f + Mathf.Sin(_elapsed * 2f) * 0.15f;
        transform.localScale = _baseScale * scaleVar;

        if (t >= 1f)
        {
            if (_owner != null) _owner.OnParticleDestroyed();
            Destroy(gameObject);
        }
    }
}
