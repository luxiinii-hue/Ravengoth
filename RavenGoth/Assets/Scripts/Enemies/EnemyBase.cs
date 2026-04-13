using UnityEngine;
using System.Collections;

/// <summary>
/// Core enemy component. Manages initialization from data, health, death, and rewards.
/// Uses soft/pushable collision — enemies have dynamic rigidbodies with low mass
/// so the player can force through groups.
/// </summary>
[RequireComponent(typeof(Damageable), typeof(Rigidbody2D))]
public class EnemyBase : MonoBehaviour
{
    [Header("Runtime (read-only)")]
    [SerializeField] private float _currentHealth;

    private EnemyData _data;
    private SpriteRenderer _spriteRenderer;
    private Damageable _damageable;

    public EnemyData Data => _data;
    public bool IsAlive => _currentHealth > 0f;
    public float HealthPercent => _data != null ? _currentHealth / _data.maxHealth : 0f;

    public event System.Action<EnemyBase> OnDeath;

    public void Initialize(EnemyData data)
    {
        _data = data;
        _currentHealth = data.maxHealth;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = Color.white;
            if (data.sprite != null)
                _spriteRenderer.sprite = data.sprite;
        }

        _damageable = GetComponent<Damageable>();
        _damageable.OnDamageReceived += HandleDamage;

        // Soft collision: low mass so player pushes through mobs
        var rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        rb.mass = 0.3f;
        rb.linearDamping = 5f;

        // Spawn animation: scale-up + fade-in
        StartCoroutine(SpawnAnimation());
    }

    private IEnumerator SpawnAnimation()
    {
        float duration = 0.25f;
        float elapsed = 0f;
        Vector3 targetScale = transform.localScale;

        // Start small and transparent
        transform.localScale = Vector3.zero;
        if (_spriteRenderer != null)
            _spriteRenderer.color = new Color(1f, 1f, 1f, 0f);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);

            // Ease-out with overshoot (back ease) for a punchy pop-in
            float overshoot = 1f + Mathf.Sin(t * Mathf.PI) * 0.2f;
            float scale = t < 1f ? t * overshoot : 1f;
            transform.localScale = targetScale * scale;

            // Fade in
            if (_spriteRenderer != null)
                _spriteRenderer.color = new Color(1f, 1f, 1f, t);

            yield return null;
        }

        transform.localScale = targetScale;
        if (_spriteRenderer != null)
            _spriteRenderer.color = Color.white;
    }

    private void HandleDamage(DamageInfo info)
    {
        _currentHealth -= info.Amount;

        StartCoroutine(DamageFlash());
        StartCoroutine(HitRecoil());

        // Knockback: push away from damage source
        if (info.Source != null)
        {
            var rb = GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 knockDir = ((Vector2)transform.position - (Vector2)info.Source.transform.position).normalized;
                float knockForce = Mathf.Clamp(info.Amount * 0.8f, 2f, 8f);
                rb.AddForce(knockDir * knockForce, ForceMode2D.Impulse);
            }
        }

        // Hit SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlayRandomSFX(AudioManager.Instance.Data.enemyHit, 0.15f);

        if (_currentHealth <= 0f)
        {
            Die();
        }
    }

    private IEnumerator DamageFlash()
    {
        if (_spriteRenderer != null)
        {
            _spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
            if (_spriteRenderer != null)
                _spriteRenderer.color = Color.white;
        }
    }

    private IEnumerator HitRecoil()
    {
        Vector3 baseScale = transform.localScale;
        float elapsed = 0f;
        float duration = 0.1f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            // Quick squash-stretch punch: expand then snap back
            float punch = 1f + (1f - t * t) * 0.2f;
            transform.localScale = baseScale * punch;
            yield return null;
        }

        transform.localScale = baseScale;
    }

    private void Die()
    {
        _damageable.OnDamageReceived -= HandleDamage;

        // Death SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlayRandomSFX(AudioManager.Instance.Data.enemyDeath, 0.2f);

        // Drop loot
        if (LootDropper.Instance != null && _data != null)
            LootDropper.Instance.DropLoot(transform.position, _data.spawnCost);

        // Play death VFX, then signal death for pooling
        DeathEffect.Play(gameObject, () =>
        {
            OnDeath?.Invoke(this);
        });

        // Game feel on kill
        GameFeel.OnEnemyKilled();
    }

    private void OnDisable()
    {
        if (_damageable != null)
            _damageable.OnDamageReceived -= HandleDamage;
    }
}
