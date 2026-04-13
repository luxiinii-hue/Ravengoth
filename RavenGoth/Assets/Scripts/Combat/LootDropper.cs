using UnityEngine;

/// <summary>
/// Singleton that spawns pickup items when enemies die.
/// Reference sprites for each pickup type via inspector.
/// </summary>
public class LootDropper : MonoBehaviour
{
    public static LootDropper Instance { get; private set; }

    [Header("Pickup Sprites")]
    [SerializeField] private Sprite experienceSprite;  // Art/Pickups/Experience
    [SerializeField] private Sprite goldSprite;         // Art/Pickups/Coin
    [SerializeField] private Sprite healthSprite;       // Art/Pickups/HealthPickup

    [Header("Drop Rates")]
    [SerializeField] private float goldDropChance = 0.25f;
    [SerializeField] private float healthDropChance = 0.08f;
    [SerializeField] private int baseExpValue = 5;
    [SerializeField] private int baseGoldValue = 3;
    [SerializeField] private float healthAmount = 15f;

    [Header("Scatter")]
    [SerializeField] private float scatterRadius = 0.5f;

    private Transform _player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    /// <summary>
    /// Drop loot at position when an enemy dies.
    /// </summary>
    public void DropLoot(Vector3 position, int enemySpawnCost)
    {
        if (_player == null)
        {
            var playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
        }

        // Always drop experience
        int expValue = baseExpValue + enemySpawnCost * 2;
        SpawnPickup(position, PickupItem.PickupType.Experience, expValue, experienceSprite);

        // Chance to drop gold
        if (Random.value < goldDropChance)
        {
            Vector2 offset = Random.insideUnitCircle * scatterRadius;
            int goldValue = baseGoldValue + enemySpawnCost;
            SpawnPickup(position + (Vector3)offset, PickupItem.PickupType.Gold, goldValue, goldSprite);
        }

        // Rare health drop
        if (Random.value < healthDropChance)
        {
            Vector2 offset = Random.insideUnitCircle * scatterRadius;
            SpawnPickup(position + (Vector3)offset, PickupItem.PickupType.Health, healthAmount, healthSprite);
        }
    }

    private void SpawnPickup(Vector3 position, PickupItem.PickupType type, float value, Sprite sprite)
    {
        if (sprite == null) return;

        var obj = new GameObject($"Pickup_{type}");
        obj.transform.position = position;

        var pickup = obj.AddComponent<PickupItem>();
        pickup.Init(type, value, sprite, _player);
    }
}
