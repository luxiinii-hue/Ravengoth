using UnityEngine;

/// <summary>
/// R ultimate: Costs 30% current HP. Grants massive attack speed buff
/// and bonus lifesteal for the duration. "Gamble to win" fantasy.
/// </summary>
public class BloodFrenzy : AbilityBase
{
    [SerializeField] private float attackSpeedMultiplier = 0.65f; // +65% attack speed
    [SerializeField] private float bonusLifesteal = 0.15f;        // +15% lifesteal during ult
    [SerializeField] private float frenzyDuration = 7f;

    protected override void Execute()
    {
        // HP cost is handled by AbilityBase via abilityData.healthCostPercent (set to 0.30)
        // Apply the frenzy buffs
        var statusEffects = GetComponent<StatusEffectManager>();
        if (statusEffects != null)
        {
            statusEffects.ApplyEffect(
                StatusEffectManager.EffectType.AttackSpeedBuff,
                attackSpeedMultiplier,
                frenzyDuration);

            statusEffects.ApplyEffect(
                StatusEffectManager.EffectType.BonusLifesteal,
                bonusLifesteal,
                frenzyDuration);
        }

        // TODO: VFX — red aura, screen shake, blood particles
        // TODO: SFX — frenzy activation sound
    }
}
