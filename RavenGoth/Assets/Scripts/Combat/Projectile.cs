using UnityEngine;

/// <summary>
/// A projectile that moves in a direction, damages enemies on contact, and returns to pool.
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

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.freezeRotation = true;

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

        _rb.linearVelocity = _direction * data.speed;
    }

    private void Update()
    {
        _lifetimeRemaining -= Time.deltaTime;
        if (_lifetimeRemaining <= 0f)
        {
            ReturnToPool();
        }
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
        _rb.linearVelocity = Vector2.zero;
        ProjectilePool.Instance.Return(this);
    }
}
