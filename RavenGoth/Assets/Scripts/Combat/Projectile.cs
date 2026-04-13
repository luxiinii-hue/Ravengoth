using UnityEngine;

/// <summary>
/// A projectile that moves in a direction, damages enemies on contact, and returns to pool.
/// Leaves a fading sprite trail for visual richness.
/// </summary>
[RequireComponent(typeof(Rigidbody2D), typeof(CircleCollider2D))]
public class Projectile : MonoBehaviour
{
    private ProjectileData _data;
    private Vector2 _direction;
    private float _lifetimeRemaining;
    private int _piercesRemaining;
    private GameObject _owner;
    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private CircleCollider2D _collider;

    private float _speed;

    [Header("Impact VFX")]
    [SerializeField] private Sprite[] impactFrames;

    // Trail state
    private float _trailTimer;
    private const float TrailInterval = 0.04f;
    private const float TrailLifetime = 0.15f;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.bodyType = RigidbodyType2D.Kinematic;

        _collider = GetComponent<CircleCollider2D>();
        _collider.isTrigger = true;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void Initialize(ProjectileData data, Vector2 direction, GameObject owner)
    {
        _data = data;
        _direction = direction.normalized;
        _owner = owner;
        _lifetimeRemaining = data.lifetime;
        _piercesRemaining = data.pierceCount;
        _trailTimer = 0f;

        _collider.radius = data.size;

        if (_spriteRenderer != null && data.sprite != null)
        {
            _spriteRenderer.sprite = data.sprite;
        }

        if (data.rotateToFaceDirection)
        {
            float angle = Mathf.Atan2(_direction.y, _direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }

        _speed = data.speed;
    }

    private void Update()
    {
        _lifetimeRemaining -= Time.deltaTime;
        if (_lifetimeRemaining <= 0f)
        {
            ReturnToPool();
            return;
        }

        // Kinematic movement — passes through solid colliders, only triggers detect hits
        transform.Translate(_direction * _speed * Time.deltaTime, Space.World);

        // Fading sprite trail
        _trailTimer += Time.deltaTime;
        if (_trailTimer >= TrailInterval && _spriteRenderer != null && _spriteRenderer.sprite != null)
        {
            _trailTimer -= TrailInterval;
            SpawnTrailGhost();
        }
    }

    private void SpawnTrailGhost()
    {
        var ghost = new GameObject("ProjectileTrail");
        ghost.transform.position = transform.position;
        ghost.transform.rotation = transform.rotation;
        ghost.transform.localScale = transform.localScale * 0.8f;

        var sr = ghost.AddComponent<SpriteRenderer>();
        sr.sprite = _spriteRenderer.sprite;
        sr.sortingOrder = _spriteRenderer.sortingOrder - 1;
        sr.color = new Color(
            _spriteRenderer.color.r,
            _spriteRenderer.color.g,
            _spriteRenderer.color.b,
            0.4f);

        var fader = ghost.AddComponent<SpriteFader>();
        fader.Init(TrailLifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var damageable = other.GetComponent<Damageable>();
        if (damageable == null) return;

        // Don't hit owner's team
        var ownerDamageable = _owner != null ? _owner.GetComponent<Damageable>() : null;
        if (ownerDamageable != null && ownerDamageable.DamageTeam == damageable.DamageTeam)
            return;

        var damageInfo = new DamageInfo
        {
            Amount = _data.damage,
            Type = _data.damageType,
            Source = _owner,
            LifestealRatio = _data.lifestealRatio,
        };

        damageable.ReceiveDamage(damageInfo);

        // Impact VFX at hit position
        if (impactFrames != null && impactFrames.Length > 0)
        {
            AbilityVFX.Spawn(impactFrames, transform.position, fps: 20f, scale: 0.6f);
        }

        if (_piercesRemaining <= 0)
        {
            ReturnToPool();
        }
        else
        {
            _piercesRemaining--;
        }
    }

    private void ReturnToPool()
    {
        ProjectilePool.Instance.Return(this);
    }
}
