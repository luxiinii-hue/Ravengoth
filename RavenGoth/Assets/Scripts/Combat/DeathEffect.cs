using UnityEngine;
using System.Collections;

/// <summary>
/// Plays a satisfying death effect: white flash → shrink to zero with ease-in →
/// burst of tinted particle sprites → optional SFX. Then returns to pool or destroys.
///
/// Call DeathEffect.Play() from EnemyBase.Die() instead of immediately deactivating.
/// </summary>
public static class DeathEffect
{
    /// <summary>
    /// Play a death animation on the given enemy. Returns the duration so the caller
    /// can wait before pooling.
    /// </summary>
    public static float Play(GameObject target, System.Action onComplete = null)
    {
        float duration = 0.35f;

        // Need a MonoBehaviour to run coroutine — use the target itself
        var runner = target.GetComponent<MonoBehaviour>();
        if (runner != null && runner.gameObject.activeInHierarchy)
        {
            runner.StartCoroutine(DeathRoutine(target, duration, onComplete));
        }
        else
        {
            // Fallback: just invoke complete immediately
            onComplete?.Invoke();
        }
        return duration;
    }

    private static IEnumerator DeathRoutine(GameObject target, float duration, System.Action onComplete)
    {
        var sr = target.GetComponentInChildren<SpriteRenderer>();
        if (sr == null)
        {
            onComplete?.Invoke();
            yield break;
        }

        Vector3 originalScale = target.transform.localScale;
        Color originalColor = sr.color;
        Sprite deathSprite = sr.sprite;

        // Phase 1: Flash white (0.05s)
        sr.color = Color.white;
        yield return new WaitForSeconds(0.05f);

        // Phase 2: Shrink to zero with ease-in (0.25s) + tint red
        float shrinkTime = 0.25f;
        float elapsed = 0f;

        while (elapsed < shrinkTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / shrinkTime);

            // Ease-in: slow start, fast end (cubic)
            float easedT = t * t * t;

            target.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, easedT);

            // Tint from white through red to transparent
            float red = Mathf.Lerp(1f, 0.8f, t);
            sr.color = new Color(red, 1f - t, 1f - t, 1f - t * 0.5f);

            yield return null;
        }

        // Phase 3: Spawn burst particles
        SpawnDeathParticles(target.transform.position, deathSprite, originalScale);

        // Restore scale for pooling
        target.transform.localScale = originalScale;
        sr.color = originalColor;

        onComplete?.Invoke();
    }

    /// <summary>
    /// Spawns 4-6 small sprite fragments that burst outward and fade.
    /// Uses the enemy's own sprite tinted red for a visceral feel.
    /// </summary>
    private static void SpawnDeathParticles(Vector3 position, Sprite sprite, Vector3 originalScale)
    {
        if (sprite == null) return;

        int count = Random.Range(4, 7);
        for (int i = 0; i < count; i++)
        {
            var particle = new GameObject("DeathParticle");
            particle.transform.position = position;

            var sr = particle.AddComponent<SpriteRenderer>();
            sr.sprite = sprite;
            sr.sortingOrder = 10;

            // Small, tinted red
            float particleScale = Random.Range(0.15f, 0.35f) * originalScale.x;
            particle.transform.localScale = Vector3.one * particleScale;
            sr.color = new Color(0.9f, 0.2f, 0.15f, 0.8f);

            // Burst outward
            var mover = particle.AddComponent<DeathParticleMover>();
            Vector2 burstDir = Random.insideUnitCircle.normalized;
            float burstSpeed = Random.Range(3f, 6f);
            float lifetime = Random.Range(0.3f, 0.5f);
            mover.Init(burstDir, burstSpeed, lifetime);
        }
    }
}

/// <summary>
/// Moves a death particle outward with deceleration, spins, and fades.
/// </summary>
public class DeathParticleMover : MonoBehaviour
{
    private Vector2 _direction;
    private float _speed;
    private float _lifetime;
    private float _elapsed;
    private SpriteRenderer _sr;
    private float _spinSpeed;

    public void Init(Vector2 direction, float speed, float lifetime)
    {
        _direction = direction;
        _speed = speed;
        _lifetime = lifetime;
        _sr = GetComponent<SpriteRenderer>();
        _spinSpeed = Random.Range(-720f, 720f); // random rotation
    }

    private void Update()
    {
        _elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(_elapsed / _lifetime);

        // Decelerate
        float currentSpeed = _speed * (1f - t);
        transform.position += (Vector3)(_direction * currentSpeed * Time.deltaTime);

        // Spin
        transform.Rotate(0f, 0f, _spinSpeed * Time.deltaTime);

        // Fade out
        if (_sr != null)
        {
            var c = _sr.color;
            c.a = Mathf.Lerp(0.8f, 0f, t);
            _sr.color = c;
        }

        // Shrink slightly
        float scale = Mathf.Lerp(1f, 0.3f, t);
        transform.localScale *= (1f - Time.deltaTime * 2f);

        if (t >= 1f) Destroy(gameObject);
    }
}
