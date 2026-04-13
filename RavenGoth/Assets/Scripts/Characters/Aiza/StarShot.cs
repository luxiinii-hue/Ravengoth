using UnityEngine;

/// <summary>
/// Q ability: Fire a star projectile at cursor location.
/// Explodes on arrival dealing AoE damage and slowing enemies.
/// Bread-and-butter ability — moderate cooldown, reliable damage + CC.
/// </summary>
public class StarShot : AbilityBase
{
    [SerializeField] private ProjectileData starProjectileData;
    [SerializeField] private GameObject impactEffectPrefab;

    [Header("VFX")]
    [SerializeField] private Sprite[] explosionFrames; // Effects/Aiza/StarShot/StarShot_Q_0-9

    private StarDustPassive _starDust;

    protected override void Awake()
    {
        base.Awake();
        _starDust = GetComponent<StarDustPassive>();
    }

    protected override void Execute()
    {
        Vector2 origin = transform.position;
        Vector2 target = InputManager.Instance.AimWorldPosition;
        Vector2 direction = (target - origin).normalized;

        // SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.starShot);

        // Fire a projectile that explodes on hit
        var proj = ProjectilePool.Instance.Get(
            starProjectileData, origin, direction, gameObject);

        // The explosion behavior will be handled by a component on the projectile
        var explosion = proj.gameObject.GetComponent<StarShotExplosion>();
        if (explosion == null)
            explosion = proj.gameObject.AddComponent<StarShotExplosion>();

        float damageMultiplier = _starDust != null ? _starDust.BonusDamageMultiplier : 1f;
        explosion.Initialize(
            abilityData.damage * damageMultiplier,
            abilityData.radius,
            abilityData.slowPercent,
            abilityData.slowDuration,
            gameObject,
            explosionFrames);
    }
}

/// <summary>
/// Attached to the Star Shot projectile — triggers AoE explosion + slow on impact.
/// </summary>
public class StarShotExplosion : MonoBehaviour
{
    private float _damage;
    private float _radius;
    private float _slowPercent;
    private float _slowDuration;
    private GameObject _owner;
    private Sprite[] _vfxFrames;
    private bool _initialized;

    public void Initialize(float damage, float radius, float slowPercent, float slowDuration,
        GameObject owner, Sprite[] vfxFrames = null)
    {
        _damage = damage;
        _radius = radius;
        _slowPercent = slowPercent;
        _slowDuration = slowDuration;
        _owner = owner;
        _vfxFrames = vfxFrames;
        _initialized = true;
    }

    private void OnDisable()
    {
        if (!_initialized) return;

        // Explode at current position when projectile is returned to pool
        var damageInfo = new DamageInfo
        {
            Amount = _damage,
            Type = DamageInfo.DamageType.Magical,
            Source = _owner,
        };

        var hits = AreaOfEffect.DamageInRadius(
            transform.position, _radius, damageInfo, Damageable.Team.Player);

        // Apply slow to all hit enemies
        foreach (var hit in hits)
        {
            var statusEffects = hit.GetComponent<StatusEffectManager>();
            if (statusEffects != null)
            {
                statusEffects.ApplyEffect(
                    StatusEffectManager.EffectType.Slow, _slowPercent, _slowDuration);
            }
        }

        // Explosion VFX — animated star burst at impact point
        if (_vfxFrames != null && _vfxFrames.Length > 0)
        {
            AbilityVFX.Spawn(_vfxFrames, transform.position, fps: 18f,
                scale: _radius * 0.8f, sortingOrder: 6);
        }

        _initialized = false;
    }
}
