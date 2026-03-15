using UnityEngine;

/// <summary>
/// Routes input (Q/E/R) to the character's equipped abilities.
/// Abilities are MonoBehaviour components on the same GameObject.
/// </summary>
public class AbilitySystem : MonoBehaviour
{
    [SerializeField] private AbilityBase abilityQ;
    [SerializeField] private AbilityBase abilityE;
    [SerializeField] private AbilityBase abilityR;

    public AbilityBase AbilityQ => abilityQ;
    public AbilityBase AbilityE => abilityE;
    public AbilityBase AbilityR => abilityR;

    private void Update()
    {
        if (InputManager.Instance == null) return;

        if (InputManager.Instance.AbilityQPressed && abilityQ != null)
        {
            abilityQ.TryActivate();
        }

        if (InputManager.Instance.AbilityEPressed && abilityE != null)
        {
            abilityE.TryActivate();
        }

        if (InputManager.Instance.AbilityRPressed && abilityR != null)
        {
            abilityR.TryActivate();
        }
    }
}
