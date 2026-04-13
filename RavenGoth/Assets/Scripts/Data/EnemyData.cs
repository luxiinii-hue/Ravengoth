using UnityEngine;

[CreateAssetMenu(fileName = "NewEnemy", menuName = "Ravengoth/EnemyData")]
public class EnemyData : ScriptableObject
{
    [Header("Identity")]
    public string enemyName;
    public Sprite sprite;

    [Header("Stats")]
    public float maxHealth = 30f;
    public float moveSpeed = 3f;
    public float contactDamage = 10f;
    public float attackCooldown = 1f;

    [Header("Spawning")]
    public int spawnCost = 1;
    public int minWaveLevel = 1;

    [Header("Rewards")]
    public int xpReward = 5;
    public float goldReward = 1f;

    [Header("Behavior")]
    public EnemyBehaviorType behaviorType = EnemyBehaviorType.Chaser;
    public float detectionRange = 15f;
    public float attackRange = 0.8f;
}

public enum EnemyBehaviorType
{
    Chaser,
    Wanderer,
    Ranged,
    Swarm,
}
