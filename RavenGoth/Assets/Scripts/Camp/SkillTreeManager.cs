using UnityEngine;

/// <summary>
/// Manages the communal skill tree — purchasing nodes and calculating
/// aggregate stat modifiers that apply to all characters.
/// </summary>
public class SkillTreeManager : MonoBehaviour
{
    [SerializeField] private SkillTreeData skillTreeData;
    [SerializeField] private GameProgressData progressData;

    public bool CanPurchase(SkillNode node)
    {
        if (progressData.purchasedSkillNodes.Contains(node.nodeId)) return false;
        if (progressData.skillPoints < node.cost) return false;

        if (node.prerequisites != null)
        {
            foreach (var prereq in node.prerequisites)
            {
                if (!progressData.purchasedSkillNodes.Contains(prereq)) return false;
            }
        }

        return true;
    }

    public void PurchaseNode(SkillNode node)
    {
        if (!CanPurchase(node)) return;

        progressData.skillPoints -= node.cost;
        progressData.purchasedSkillNodes.Add(node.nodeId);
    }

    public bool IsNodePurchased(string nodeId)
    {
        return progressData.purchasedSkillNodes.Contains(nodeId);
    }

    /// <summary>
    /// Called at gameplay start. Returns aggregate stat modifiers
    /// from all purchased skill tree nodes.
    /// </summary>
    public static SkillTreeModifiers CalculateModifiers(SkillTreeData tree, GameProgressData progress)
    {
        var mods = new SkillTreeModifiers();
        if (tree == null || tree.nodes == null) return mods;

        foreach (var node in tree.nodes)
        {
            if (!progress.purchasedSkillNodes.Contains(node.nodeId)) continue;

            switch (node.effect.type)
            {
                case SkillEffectType.MaxHealthPercent: mods.maxHealthPercent += node.effect.value; break;
                case SkillEffectType.ManaRegenFlat: mods.manaRegenFlat += node.effect.value; break;
                case SkillEffectType.AttackSpeedPercent: mods.attackSpeedPercent += node.effect.value; break;
                case SkillEffectType.DamagePercent: mods.damagePercent += node.effect.value; break;
                case SkillEffectType.MoveSpeedPercent: mods.moveSpeedPercent += node.effect.value; break;
                case SkillEffectType.CritChanceFlat: mods.critChanceFlat += node.effect.value; break;
                case SkillEffectType.GoldGainPercent: mods.goldGainPercent += node.effect.value; break;
                case SkillEffectType.DashCooldownReduction: mods.dashCooldownReduction += node.effect.value; break;
            }
        }

        return mods;
    }
}

public struct SkillTreeModifiers
{
    public float maxHealthPercent;
    public float manaRegenFlat;
    public float attackSpeedPercent;
    public float damagePercent;
    public float moveSpeedPercent;
    public float critChanceFlat;
    public float goldGainPercent;
    public float dashCooldownReduction;
}
