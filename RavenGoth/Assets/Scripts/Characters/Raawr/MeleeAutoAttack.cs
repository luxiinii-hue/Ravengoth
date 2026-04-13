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

    [Header("VFX")]
    [SerializeField] private Sprite swipeSprite; // Effects/Raawr/Abilities/MeleeSwipe

    private CharacterBase _character;
    private StatusEffectManager _statusEffects;
    private RagePassive _rage;
    private float _attackTimer;

    private void Awake()
    {
        _character = GetComponent<CharacterBase>();
        _statusEffects = GetComponent<StatusEffectManager>();
        _rage = GetComponent<RagePassive>();
    }

    private void Update()
    {
        if (!_character.IsAlive) return;

        float attackRate = _character.Data.autoAttackRate;

        // Rage attack speed bonus
        if (_rage != null)
            attackRate *= _rage.AttackSpeedFromRage;

        // Status effect attack speed bonus (e.g. Blood Frenzy)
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

        // Swipe VFX — flash the swipe sprite in the attack direction
        if (swipeSprite != null)
        {
            Vector3 vfxPos = transform.position + (Vector3)(forward * swipeRadius * 0.5f);
            AbilityVFX.SpawnFlash(swipeSprite, vfxPos, 0.15f, 1.5f,
                new Color(0.9f, 0.2f, 0.15f, 0.7f), 4);
        }

        // SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.meleeSwipe, 0.15f);

        // Build rage on hit
        if (hits.Count > 0 && _rage != null)
        {
            _rage.OnDealtDamage();
        }
    }
}
