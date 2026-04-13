using UnityEngine;

/// <summary>
/// Base class attached to every character.
/// Manages health, resource, and references to data + components.
/// </summary>
public class CharacterBase : MonoBehaviour
{
    [SerializeField] private CharacterData characterData;

    [Header("Runtime (read-only)")]
    [SerializeField] private float _currentHealth;
    [SerializeField] private float _currentResource;

    public float CurrentHealth
    {
        get => _currentHealth;
        private set => _currentHealth = value;
    }
    public float MaxHealth => characterData.maxHealth;
    public float CurrentResource
    {
        get => _currentResource;
        private set => _currentResource = value;
    }
    public float MaxResource => characterData.maxResource;
    public ResourceType ResourceType => characterData.resourceType;
    public CharacterData Data => characterData;
    public bool IsAlive => CurrentHealth > 0f;

    public event System.Action<float, float> OnHealthChanged;
    public event System.Action<float, float> OnResourceChanged;
    public event System.Action OnDeath;

    private void Start()
    {
        CurrentHealth = characterData.maxHealth;
        CurrentResource = characterData.maxResource;
    }

    private void Update()
    {
        if (IsAlive)
        {
            if (characterData.healthRegenPerSecond > 0f)
                Heal(characterData.healthRegenPerSecond * Time.deltaTime);

            RegenerateResource(characterData.resourceRegenPerSecond * Time.deltaTime);
        }
    }

    public void TakeDamage(float amount)
    {
        if (!IsAlive) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0f)
        {
            OnDeath?.Invoke();
        }
    }

    public void Heal(float amount)
    {
        if (!IsAlive) return;

        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public bool TrySpendResource(float amount)
    {
        if (CurrentResource < amount) return false;

        CurrentResource -= amount;
        OnResourceChanged?.Invoke(CurrentResource, MaxResource);
        return true;
    }

    public void RegenerateResource(float amount)
    {
        if (amount <= 0f) return;
        CurrentResource = Mathf.Min(MaxResource, CurrentResource + amount);
        OnResourceChanged?.Invoke(CurrentResource, MaxResource);
    }

    public void PayHealthCost(float percentCurrent)
    {
        float cost = CurrentHealth * percentCurrent;
        CurrentHealth = Mathf.Max(1f, CurrentHealth - cost);
        OnHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }
}
