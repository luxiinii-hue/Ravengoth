using UnityEngine;
using System.Collections;

/// <summary>
/// Collectable pickup that magnetizes toward the player when close.
/// Spawned by enemies on death. Applies effect on collection.
/// </summary>
public class PickupItem : MonoBehaviour
{
    public enum PickupType { Experience, Gold, Health }

    [Header("Config")]
    [SerializeField] private PickupType pickupType = PickupType.Experience;
    [SerializeField] private float value = 1f;
    [SerializeField] private float magnetRadius = 3f;
    [SerializeField] private float magnetSpeed = 8f;
    [SerializeField] private float collectRadius = 0.5f;

    [Header("Animation")]
    [SerializeField] private float bobAmplitude = 0.1f;
    [SerializeField] private float bobFrequency = 2f;

    private Transform _player;
    private Vector3 _basePosition;
    private float _spawnTime;
    private SpriteRenderer _sr;
    private bool _collected;

    /// <summary>
    /// Initialize the pickup after spawning.
    /// </summary>
    public void Init(PickupType type, float value, Sprite sprite, Transform player)
    {
        pickupType = type;
        this.value = value;
        _player = player;
        _basePosition = transform.position;
        _spawnTime = Time.time;
        _collected = false;

        _sr = GetComponent<SpriteRenderer>();
        if (_sr == null)
            _sr = gameObject.AddComponent<SpriteRenderer>();

        if (sprite != null)
            _sr.sprite = sprite;

        _sr.sortingOrder = 1;

        // Scale based on value
        float scale = type == PickupType.Experience ? 0.4f : 0.5f;
        transform.localScale = Vector3.one * scale;
    }

    private void Update()
    {
        if (_collected) return;

        // Find player if not cached
        if (_player == null)
        {
            var playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
            else return;
        }

        float distToPlayer = Vector2.Distance(transform.position, _player.position);

        // Magnetic pull when close
        if (distToPlayer < magnetRadius)
        {
            float pullStrength = 1f - (distToPlayer / magnetRadius);
            float speed = magnetSpeed * pullStrength * pullStrength; // quadratic pull
            transform.position = Vector3.MoveTowards(
                transform.position, _player.position, speed * Time.deltaTime);
        }
        else
        {
            // Bob animation when idle
            float bob = Mathf.Sin((Time.time - _spawnTime) * bobFrequency) * bobAmplitude;
            transform.position = _basePosition + Vector3.up * bob;
        }

        // Collect
        if (distToPlayer < collectRadius)
        {
            Collect();
        }
    }

    private void Collect()
    {
        _collected = true;

        switch (pickupType)
        {
            case PickupType.Experience:
                // Experience stored on GameProgressData
                if (GameManager.Instance != null && GameManager.Instance.ProgressData != null)
                    GameManager.Instance.ProgressData.experience += (int)value;
                break;

            case PickupType.Gold:
                if (GameManager.Instance != null && GameManager.Instance.ProgressData != null)
                    GameManager.Instance.ProgressData.gold += (int)value;
                if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.goldPickup, 0.2f);
                break;

            case PickupType.Health:
                if (GameManager.Instance != null && GameManager.Instance.ActiveCharacter != null)
                    GameManager.Instance.ActiveCharacter.Heal(value);
                if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
                    AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.healthPickup, 0.1f);
                break;
        }

        // Collection burst VFX
        StartCoroutine(CollectionBurst());
    }

    private IEnumerator CollectionBurst()
    {
        if (_sr == null)
        {
            Destroy(gameObject);
            yield break;
        }

        Sprite collectSprite = _sr.sprite;
        Color burstColor = pickupType switch
        {
            PickupType.Gold => new Color(1f, 0.85f, 0.2f),
            PickupType.Health => new Color(0.3f, 1f, 0.4f),
            _ => new Color(0.6f, 0.8f, 1f) // experience = blue-white
        };

        // Phase 1: Quick scale punch (enlarge 2x then shrink to 0 over 0.15s)
        Vector3 startScale = transform.localScale;
        float elapsed = 0f;
        float punchDuration = 0.12f;

        while (elapsed < punchDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / punchDuration);

            // Quick pop up then shrink away
            float scale;
            if (t < 0.3f)
                scale = Mathf.Lerp(1f, 1.8f, t / 0.3f); // grow
            else
                scale = Mathf.Lerp(1.8f, 0f, (t - 0.3f) / 0.7f); // shrink

            transform.localScale = startScale * scale;

            // Brighten toward burst color
            _sr.color = Color.Lerp(Color.white, burstColor, t);

            yield return null;
        }

        // Phase 2: Spawn burst particles
        SpawnCollectionParticles(transform.position, collectSprite, burstColor);

        Destroy(gameObject);
    }

    private void SpawnCollectionParticles(Vector3 position, Sprite sprite, Color color)
    {
        if (sprite == null) return;

        int count = Random.Range(4, 7);
        for (int i = 0; i < count; i++)
        {
            var particle = new GameObject("PickupParticle");
            particle.transform.position = position;

            var sr = particle.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 12;
            sr.color = new Color(color.r, color.g, color.b, 0.9f);

            float particleScale = Random.Range(0.1f, 0.25f);
            particle.transform.localScale = Vector3.one * particleScale;

            var mover = particle.AddComponent<DeathParticleMover>();
            Vector2 burstDir = Random.insideUnitCircle.normalized;
            float burstSpeed = Random.Range(2f, 5f);
            float lifetime = Random.Range(0.2f, 0.4f);
            mover.Init(burstDir, burstSpeed, lifetime);
        }
    }
}
