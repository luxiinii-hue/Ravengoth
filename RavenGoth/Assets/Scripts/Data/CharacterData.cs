using UnityEngine;

/// <summary>
/// ScriptableObject holding base stats for a character.
/// Create instances via Assets > Create > Ravengoth > CharacterData.
/// </summary>
[CreateAssetMenu(fileName = "NewCharacter", menuName = "Ravengoth/CharacterData")]
public class CharacterData : ScriptableObject
{
    [Header("Identity")]
    public string characterName;
    public Sprite portrait;
    public Sprite gameplaySprite;

    [Header("Movement")]
    public float moveSpeed = 5f;
    public float dashSpeed = 15f;
    public float dashDuration = 0.15f;
    public float dashCooldown = 1.5f;

    [Header("Health")]
    public float maxHealth = 100f;
    public float healthRegenPerSecond = 0f;

    [Header("Resource")]
    public ResourceType resourceType;
    public float maxResource = 100f;
    public float resourceRegenPerSecond = 2f;

    [Header("Combat")]
    public float autoAttackDamage = 10f;
    public float autoAttackRate = 4f;
    public float autoAttackProjectileSpeed = 12f;
    public float autoAttackRange = 10f;
}

public enum ResourceType
{
    None,
    Mana,
    Energy,
    Rage
}
