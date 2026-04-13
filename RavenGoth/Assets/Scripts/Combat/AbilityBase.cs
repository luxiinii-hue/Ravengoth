using UnityEngine;

/// <summary>
/// Abstract base class for character abilities.
/// Subclasses override Execute() to implement specific behavior.
/// Handles cooldown tracking and resource cost validation.
/// </summary>
public abstract class AbilityBase : MonoBehaviour
{
    [SerializeField] protected AbilityData abilityData;

    protected CharacterBase character;
    private float _cooldownRemaining;

    public AbilityData Data => abilityData;
    public float CooldownRemaining => _cooldownRemaining;
    public float CooldownPercent => abilityData.cooldown > 0f
        ? _cooldownRemaining / abilityData.cooldown
        : 0f;
    public bool IsReady => _cooldownRemaining <= 0f;

    protected virtual void Awake()
    {
        character = GetComponent<CharacterBase>();
    }

    private void Update()
    {
        if (_cooldownRemaining > 0f)
        {
            _cooldownRemaining -= Time.deltaTime;
        }

        OnUpdate();
    }

    /// <summary>
    /// Override for per-frame logic (e.g. buff timers).
    /// </summary>
    protected virtual void OnUpdate() { }

    /// <summary>
    /// Attempt to use this ability. Returns true if successfully cast.
    /// </summary>
    public bool TryActivate()
    {
        if (!IsReady) return false;
        if (!character.IsAlive) return false;
        if (!CanExecute()) return false;

        // Check resource cost
        if (abilityData.resourceCost > 0f && !character.TrySpendResource(abilityData.resourceCost))
            return false;

        // Check health cost
        if (abilityData.healthCostPercent > 0f)
        {
            character.PayHealthCost(abilityData.healthCostPercent);
        }

        Execute();
        _cooldownRemaining = abilityData.cooldown;
        return true;
    }

    /// <summary>
    /// Override to add custom activation conditions (e.g. rage requirement).
    /// </summary>
    protected virtual bool CanExecute() => true;

    /// <summary>
    /// Override to implement the ability's actual effect.
    /// </summary>
    protected abstract void Execute();
}
