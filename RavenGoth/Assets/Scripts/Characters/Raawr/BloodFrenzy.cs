using UnityEngine;
using System.Collections;

/// <summary>
/// R ultimate: Requires 100 rage. Grants massive attack speed buff
/// and bonus lifesteal for the duration. When frenzy ends, rage
/// drops to 35 (calming down). Rage keeps building during frenzy.
/// </summary>
public class BloodFrenzy : AbilityBase
{
    [SerializeField] private float attackSpeedMultiplier = 0.65f; // +65% attack speed
    [SerializeField] private float bonusLifesteal = 0.15f;        // +15% lifesteal during ult
    [SerializeField] private float frenzyDuration = 7f;
    [SerializeField] private float postFrenzyRage = 35f;

    [Header("VFX")]
    [SerializeField] private Sprite[] frenzyFrames; // Effects/Raawr/BloodFrenzy/BloodFrenzy_0-5

    private RagePassive _rage;
    private AbilityVFX _activeAura;

    protected override void Awake()
    {
        base.Awake();
        _rage = GetComponent<RagePassive>();
    }

    protected override bool CanExecute()
    {
        return _rage != null && _rage.IsMaxRage;
    }

    protected override void Execute()
    {
        // Ultimate activation feel
        GameFeel.OnUltimateActivated();

        // SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.bloodFrenzyActivate);

        // Spawn looping blood aura VFX on player
        if (frenzyFrames != null && frenzyFrames.Length > 0)
        {
            _activeAura = AbilityVFX.Spawn(frenzyFrames, transform.position,
                fps: 10f, scale: 2f, parent: transform, loop: true, sortingOrder: 3);
        }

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

        // When frenzy expires, reduce rage
        StartCoroutine(FrenzyEndRoutine());
    }

    private IEnumerator FrenzyEndRoutine()
    {
        yield return new WaitForSeconds(frenzyDuration);

        // Destroy aura VFX
        if (_activeAura != null)
            Destroy(_activeAura.gameObject);

        if (_rage != null)
        {
            _rage.OnFrenzyEnded(postFrenzyRage);
        }
    }
}
