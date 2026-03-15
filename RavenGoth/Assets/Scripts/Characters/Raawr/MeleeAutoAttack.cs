using UnityEngine;

/// <summary>
/// Raa(w)r's auto-attack: frontal arc melee swipe with lifesteal.
/// Replaces the ranged AutoAttack component.
/// Arc = 120 degrees, rewards positioning (enemies must be in front).
/// </summary>
public class MeleeAutoAttack : MonoBehaviour
{
    [SerializeField] private float swipeRadius = 1.8f;
    [SerializeField] private float arcDegrees = 120f;
    [SerializeField] private float lifestealRatio = 0.10f; // 10% base

    private CharacterBase _character;
    private StatusEffectManager _statusEffects;
    private float _attackTimer;

    private void Awake()
    {
        _character = GetComponent<CharacterBase>();
        _statusEffects = GetComponent<StatusEffectManager>();
    }

    private void Update()
    {
        if (!_character.IsAlive) return;

        float attackRate = _character.Data.autoAttackRate;
        if (_statusEffects != null)
            attackRate *= _statusEffects.AttackSpeedMultiplier;

        _attackTimer -= Time.deltaTime;
        if (_attackTimer <= 0f)
        {
            Swipe();
            _attackTimer = 1f / attackRate;
        }
    }

    private void Swipe()
    {
        // Face direction = toward mouse
        Vector2 forward = (InputManager.Instance.AimWorldPosition - transform.position).normalized;

        float totalLifesteal = lifestealRatio;
        if (_statusEffects != null)
            totalLifesteal += _statusEffects.BonusLifesteal;

        var damageInfo = new DamageInfo
        {
            Amount = _character.Data.autoAttackDamage,
            Type = DamageInfo.DamageType.Physical,
            Source = gameObject,
            LifestealRatio = totalLifesteal,
        };

        var hits = AreaOfEffect.FindInArc(
            transform.position, forward, swipeRadius, arcDegrees, Damageable.Team.Enemy);

        foreach (var target in hits)
        {
            target.ReceiveDamage(damageInfo);
        }

        // TODO: Play swipe VFX/animation
    }
}
