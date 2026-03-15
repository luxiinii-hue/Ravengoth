using UnityEngine;

/// <summary>
/// Aiza's passive: collecting Grim Stars permanently increases spell damage.
/// Each star gives +3% spell damage (stacks infinitely for late-game scaling).
/// </summary>
public class StarDustPassive : MonoBehaviour
{
    [SerializeField] private float damagePerStack = 0.03f; // 3% per star

    public int StarCount { get; private set; }
    public float BonusDamageMultiplier => 1f + (StarCount * damagePerStack);

    public event System.Action<int> OnStarCollected;

    public void CollectStar()
    {
        StarCount++;
        OnStarCollected?.Invoke(StarCount);
        // TODO: Collection VFX + SFX
    }
}
