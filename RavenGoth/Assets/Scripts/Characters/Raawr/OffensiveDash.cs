using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// E ability: Raa(w)r becomes unstoppable and dashes through enemies toward
/// the cursor, grabbing everything in her path. Enemies cluster together
/// and she lands behind them ready to cleave.
///
/// Inspired by Yone ult:
///   Wind-up freeze → collider off (unstoppable) → near-instant dash →
///   brief hitstop on landing → enemies clump → collider back on.
/// </summary>
public class OffensiveDash : AbilityBase
{
    [SerializeField] private float dashDistance = 7f;
    [SerializeField] private float grabRadius = 2.5f;

    [Header("Feel")]
    [SerializeField] private float windupPause = 0.08f;
    [SerializeField] private float dashTime = 0.12f;
    [SerializeField] private float hitstopPause = 0.06f;

    [Header("VFX")]
    [SerializeField] private Sprite dashImpactSprite; // Effects/Raawr/Abilities/OffensiveDash

    private DashAfterimage _afterimage;

    protected override void Awake()
    {
        base.Awake();
        _afterimage = GetComponent<DashAfterimage>();
    }

    protected override void Execute()
    {
        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
    {
        Vector2 direction = (InputManager.Instance.AimWorldPosition - transform.position).normalized;
        Vector2 startPos = transform.position;
        Vector2 endPos = startPos + direction * dashDistance;

        var rb = GetComponent<Rigidbody2D>();
        var playerController = GetComponent<PlayerController>();
        var col = GetComponent<Collider2D>();

        // --- Wind-up: freeze in place for anticipation ---
        if (playerController != null) playerController.enabled = false;
        rb.linearVelocity = Vector2.zero;
        yield return new WaitForSeconds(windupPause);

        // --- Become unstoppable: disable collider so nothing blocks the dash ---
        if (col != null) col.enabled = false;

        // Start afterimage trail
        if (_afterimage != null) _afterimage.StartTrail();

        // Dash SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.dashWhoosh);

        // --- Near-instant dash using direct position (no physics interference) ---
        float elapsed = 0f;
        var caughtEnemies = new HashSet<Transform>();

        while (elapsed < dashTime)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dashTime);
            // Cubic ease-out: explosive start, sharp deceleration
            float curved = 1f - (1f - t) * (1f - t) * (1f - t);

            Vector2 currentPos = Vector2.Lerp(startPos, endPos, curved);
            transform.position = currentPos;

            // Scan for enemies along the path (OverlapCircle — no collider needed)
            var hits = Physics2D.OverlapCircleAll(currentPos, grabRadius);
            foreach (var hit in hits)
            {
                if (caughtEnemies.Contains(hit.transform)) continue;

                var damageable = hit.GetComponent<Damageable>();
                if (damageable != null && damageable.DamageTeam == Damageable.Team.Enemy)
                {
                    caughtEnemies.Add(hit.transform);

                    damageable.ReceiveDamage(new DamageInfo
                    {
                        Amount = abilityData.damage,
                        Type = DamageInfo.DamageType.Physical,
                        Source = gameObject,
                    });
                }
            }

            yield return null;
        }

        // Stop afterimage trail
        if (_afterimage != null) _afterimage.StopTrail();

        // Snap to final position
        transform.position = endPos;

        // --- Hitstop: brief freeze at the endpoint for impact ---
        if (caughtEnemies.Count > 0)
        {
            // Impact VFX + game feel
            GameFeel.OnDashImpact();
            if (dashImpactSprite != null)
            {
                AbilityVFX.SpawnExpandingFlash(dashImpactSprite, endPos,
                    0.5f, 3f, 0.35f, new Color(0.6f, 0.2f, 1f, 0.6f), 6);
            }

            yield return new WaitForSeconds(hitstopPause);

            // Cluster enemies slightly in front of Raawr (she's behind them)
            Vector2 clumpCenter = endPos - direction * 2.5f;
            foreach (var enemy in caughtEnemies)
            {
                if (enemy != null)
                {
                    Vector2 offset = Random.insideUnitCircle * 0.5f;
                    enemy.position = clumpCenter + offset;
                }
            }
        }

        // --- Restore: collider back on, return control ---
        if (col != null) col.enabled = true;
        rb.linearVelocity = Vector2.zero;
        if (playerController != null) playerController.enabled = true;
    }
}
