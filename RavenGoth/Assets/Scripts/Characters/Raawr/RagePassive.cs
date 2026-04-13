using UnityEngine;

/// <summary>
/// Raa(w)r's rage system. Rage builds from dealing and receiving damage,
/// providing scaling bonuses. Ultimate requires 100 rage to cast.
/// After 6 seconds of no gain, rage decays gradually.
/// </summary>
public class RagePassive : MonoBehaviour
{
    [Header("Rage Gain")]
    [SerializeField] private float ragePerHitDealt = 5f;
    [SerializeField] private float ragePerHitReceived = 8f;

    [Header("Rage Decay")]
    [SerializeField] private float decayDelay = 6f;
    [SerializeField] private float decayPerSecond = 12f;

    [Header("Rage Bonuses")]
    [SerializeField] private float maxAttackSpeedBonus = 0.50f; // +50% at 50 rage
    [SerializeField] private float maxMoveSpeedBonus = 0.30f;   // +30% at 100 rage

    [Header("Runtime (read-only)")]
    [SerializeField] private float _currentRage;

    public float CurrentRage => _currentRage;
    public float MaxRage => 100f;
    public bool IsMaxRage => _currentRage >= MaxRage;

    /// <summary>
    /// Attack speed multiplier from rage (1.0 at 0 rage, up to 1.5 at 50+ rage).
    /// </summary>
    public float AttackSpeedFromRage
    {
        get
        {
            float rageForSpeed = Mathf.Clamp(_currentRage, 0f, 50f);
            return 1f + (rageForSpeed / 50f) * maxAttackSpeedBonus;
        }
    }

    /// <summary>
    /// Move speed multiplier from rage (1.0 at 50 or below, up to 1.3 at 100 rage).
    /// Kicks in after attack speed is maxed — she gets faster to chase down prey.
    /// </summary>
    public float MoveSpeedFromRage
    {
        get
        {
            if (_currentRage <= 50f) return 1f;
            float rageForSpeed = _currentRage - 50f;
            return 1f + (rageForSpeed / 50f) * maxMoveSpeedBonus;
        }
    }

    public event System.Action<float, float> OnRageChanged;

    private float _timeSinceLastGain;
    private Damageable _damageable;

    private void Awake()
    {
        _damageable = GetComponent<Damageable>();
    }

    private void OnEnable()
    {
        if (_damageable != null)
            _damageable.OnDamageReceived += OnDamageReceived;
    }

    private void OnDisable()
    {
        if (_damageable != null)
            _damageable.OnDamageReceived -= OnDamageReceived;
    }

    private void Update()
    {
        _timeSinceLastGain += Time.deltaTime;

        if (_timeSinceLastGain >= decayDelay && _currentRage > 0f)
        {
            _currentRage = Mathf.Max(0f, _currentRage - decayPerSecond * Time.deltaTime);
            OnRageChanged?.Invoke(_currentRage, MaxRage);
        }
    }

    /// <summary>
    /// Called by MeleeAutoAttack when a swipe hits enemies.
    /// </summary>
    public void OnDealtDamage()
    {
        AddRage(ragePerHitDealt);
    }

    /// <summary>
    /// Called when Blood Frenzy ends. Rage drops to the post-frenzy level
    /// rather than emptying — she's calming down, not spent.
    /// </summary>
    public void OnFrenzyEnded(float postFrenzyRage = 35f)
    {
        _currentRage = Mathf.Min(_currentRage, postFrenzyRage);
        _timeSinceLastGain = 0f;
        OnRageChanged?.Invoke(_currentRage, MaxRage);
    }

    private void OnDamageReceived(DamageInfo info)
    {
        AddRage(ragePerHitReceived);
    }

    private void AddRage(float amount)
    {
        _currentRage = Mathf.Min(MaxRage, _currentRage + amount);
        _timeSinceLastGain = 0f;
        OnRageChanged?.Invoke(_currentRage, MaxRage);
    }
}
