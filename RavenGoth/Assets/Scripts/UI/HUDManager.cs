using UnityEngine;

/// <summary>
/// Master HUD orchestrator. Binds health/resource bars, ability cooldowns,
/// wave indicator, and rage bar to the active player systems.
/// Call Initialize() from GameplayInitializer after player is set up.
/// </summary>
public class HUDManager : MonoBehaviour
{
    [Header("Health & Resource")]
    [SerializeField] private HealthBar healthBar;
    [SerializeField] private HealthBar resourceBar;

    [Header("Abilities")]
    [SerializeField] private AbilityCooldownUI abilityQ;
    [SerializeField] private AbilityCooldownUI abilityE;
    [SerializeField] private AbilityCooldownUI abilityR;

    [Header("Wave")]
    [SerializeField] private WaveIndicator waveIndicator;

    [Header("Rage (Raawr only)")]
    [SerializeField] private HealthBar rageBar;
    [SerializeField] private GameObject rageBarRoot;

    private CharacterBase _character;
    private RagePassive _rage;

    public void Initialize(GameObject player, EnemySpawner spawner)
    {
        _character = player.GetComponent<CharacterBase>();

        if (_character != null)
        {
            // Health bar
            if (healthBar != null)
            {
                _character.OnHealthChanged += healthBar.SetFill;
                healthBar.SetFillImmediate(_character.CurrentHealth, _character.MaxHealth);
            }

            // Resource bar
            if (resourceBar != null)
            {
                _character.OnResourceChanged += resourceBar.SetFill;
                resourceBar.SetColorForResourceType(_character.ResourceType);
                resourceBar.SetFillImmediate(_character.CurrentResource, _character.MaxResource);

                // Hide resource bar if character has no resource
                if (_character.ResourceType == ResourceType.None)
                    resourceBar.gameObject.SetActive(false);
            }
        }

        // Rage bar (Raawr only)
        _rage = player.GetComponent<RagePassive>();
        if (_rage != null && rageBar != null)
        {
            _rage.OnRageChanged += rageBar.SetFill;
            rageBar.SetFillImmediate(_rage.CurrentRage, _rage.MaxRage);
            if (rageBarRoot != null) rageBarRoot.SetActive(true);
        }
        else
        {
            if (rageBarRoot != null) rageBarRoot.SetActive(false);
        }

        // Ability cooldowns
        var abilities = player.GetComponents<AbilityBase>();
        // Abilities order: Q(0), E(1), R(2) based on how they're added
        if (abilities.Length > 0 && abilityQ != null)
            abilityQ.Bind(abilities[0], "Q");
        if (abilities.Length > 1 && abilityE != null)
            abilityE.Bind(abilities[1], "E");
        if (abilities.Length > 2 && abilityR != null)
            abilityR.Bind(abilities[2], "R");

        // Wave indicator
        if (spawner != null && waveIndicator != null)
        {
            spawner.OnWaveStarted += waveIndicator.ShowWave;
            spawner.OnAllWavesComplete += (total) => waveIndicator.ShowAllWavesCleared();
        }
    }

    private void Update()
    {
        // Drive low-health vignette
        if (_character != null && ScreenFlash.Instance != null)
        {
            ScreenFlash.Instance.SetHealthRatio(
                _character.CurrentHealth / _character.MaxHealth);
        }
    }

    private void OnDestroy()
    {
        if (_character != null)
        {
            _character.OnHealthChanged -= healthBar.SetFill;
            if (resourceBar != null)
                _character.OnResourceChanged -= resourceBar.SetFill;
        }
        if (_rage != null && rageBar != null)
            _rage.OnRageChanged -= rageBar.SetFill;
    }
}
