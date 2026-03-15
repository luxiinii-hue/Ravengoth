using UnityEngine;

/// <summary>
/// A collectible star that spawns in the world. When Aiza walks over it,
/// she gains a permanent Star Dust stack (+3% spell damage per stack).
/// </summary>
public class StarPickup : MonoBehaviour
{
    [SerializeField] private float pickupRadius = 1f;
    [SerializeField] private float bobSpeed = 2f;
    [SerializeField] private float bobHeight = 0.2f;

    private Vector3 _basePosition;

    private void Start()
    {
        _basePosition = transform.position;
    }

    private void Update()
    {
        // Gentle bob animation
        float yOffset = Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = _basePosition + new Vector3(0f, yOffset, 0f);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        var starDust = other.GetComponent<StarDustPassive>();
        if (starDust != null)
        {
            starDust.CollectStar();
            Destroy(gameObject);
        }
    }
}
