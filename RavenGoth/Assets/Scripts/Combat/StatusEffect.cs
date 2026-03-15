using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages timed status effects (slow, haste, bonus lifesteal, etc.) on a character.
/// Attach to any GameObject with a CharacterBase.
/// </summary>
public class StatusEffectManager : MonoBehaviour
{
    private List<ActiveEffect> _activeEffects = new List<ActiveEffect>();

    // Computed modifiers (queried by other systems)
    public float MoveSpeedMultiplier { get; private set; } = 1f;
    public float AttackSpeedMultiplier { get; private set; } = 1f;
    public float BonusLifesteal { get; private set; } = 0f;
    public float BonusDamagePercent { get; private set; } = 0f;

    public void ApplyEffect(EffectType type, float magnitude, float duration)
    {
        _activeEffects.Add(new ActiveEffect
        {
            Type = type,
            Magnitude = magnitude,
            RemainingDuration = duration,
        });
        RecalculateModifiers();
    }

    private void Update()
    {
        bool changed = false;
        for (int i = _activeEffects.Count - 1; i >= 0; i--)
        {
            var e = _activeEffects[i];
            e.RemainingDuration -= Time.deltaTime;
            _activeEffects[i] = e;

            if (e.RemainingDuration <= 0f)
            {
                _activeEffects.RemoveAt(i);
                changed = true;
            }
        }
        if (changed) RecalculateModifiers();
    }

    private void RecalculateModifiers()
    {
        MoveSpeedMultiplier = 1f;
        AttackSpeedMultiplier = 1f;
        BonusLifesteal = 0f;
        BonusDamagePercent = 0f;

        foreach (var e in _activeEffects)
        {
            switch (e.Type)
            {
                case EffectType.Slow:
                    MoveSpeedMultiplier *= (1f - e.Magnitude);
                    break;
                case EffectType.AttackSpeedBuff:
                    AttackSpeedMultiplier *= (1f + e.Magnitude);
                    break;
                case EffectType.BonusLifesteal:
                    BonusLifesteal += e.Magnitude;
                    break;
                case EffectType.DamageBuff:
                    BonusDamagePercent += e.Magnitude;
                    break;
            }
        }
    }

    public enum EffectType
    {
        Slow,             // magnitude = fraction (0.25 = 25% slow)
        AttackSpeedBuff,  // magnitude = fraction (0.5 = 50% faster)
        BonusLifesteal,   // magnitude = ratio (0.15 = 15% lifesteal)
        DamageBuff,       // magnitude = fraction (0.2 = 20% more damage)
    }

    private struct ActiveEffect
    {
        public EffectType Type;
        public float Magnitude;
        public float RemainingDuration;
    }
}
