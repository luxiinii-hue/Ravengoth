using UnityEngine;

/// <summary>
/// Defines the communal skill tree — shared upgrades that benefit all characters.
/// </summary>
[CreateAssetMenu(fileName = "SkillTree", menuName = "Ravengoth/SkillTreeData")]
public class SkillTreeData : ScriptableObject
{
    public SkillNode[] nodes;
}

[System.Serializable]
public class SkillNode
{
    public string nodeId;
    public string displayName;
    public string description;
    public Sprite icon;
    public int cost = 1;
    public string[] prerequisites;
    public SkillEffect effect;
}

[System.Serializable]
public class SkillEffect
{
    public SkillEffectType type;
    public float value;
}

public enum SkillEffectType
{
    MaxHealthPercent,
    ManaRegenFlat,
    AttackSpeedPercent,
    DamagePercent,
    MoveSpeedPercent,
    CritChanceFlat,
    GoldGainPercent,
    DashCooldownReduction,
}
