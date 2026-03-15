using UnityEngine;

[CreateAssetMenu(fileName = "NewAbility", menuName = "Ravengoth/AbilityData")]
public class AbilityData : ScriptableObject
{
    public string abilityName;
    public string description;
    public Sprite icon;
    public float cooldown = 5f;
    public float resourceCost = 20f;
    public float damage = 30f;

    [Header("Optional Parameters")]
    public float radius = 0f;       // for AoE abilities
    public float duration = 0f;     // for buff/debuff abilities
    public float range = 8f;        // cast range
    public float slowPercent = 0f;  // for CC abilities
    public float slowDuration = 0f;
    public float healthCostPercent = 0f; // for abilities that cost HP (Blood Frenzy)
}
