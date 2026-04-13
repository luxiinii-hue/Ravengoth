using UnityEngine;
using System.Collections;

/// <summary>
/// Q ability: Fire a tendril skillshot in a line toward cursor.
/// Grabs all enemies in the line and pulls them toward Raa(w)r.
/// Brief 0.5s stun on pulled enemies.
/// </summary>
public class TendrilPull : AbilityBase
{
    [SerializeField] private float pullSpeed = 15f;
    [SerializeField] private float lineWidth = 1f;
    [SerializeField] private float stunDuration = 0.5f;

    [Header("VFX")]
    [SerializeField] private Sprite tendrilSprite; // Effects/Raawr/Abilities/TendrilPull

    protected override void Execute()
    {
        Vector2 origin = transform.position;
        Vector2 direction = (InputManager.Instance.AimWorldPosition - transform.position).normalized;
        float range = abilityData.range;

        // Tendril line VFX — stretched sprite along the pull direction
        if (tendrilSprite != null)
        {
            SpawnTendrilVisual(origin, direction, range);
        }

        // SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.tendrilPull);

        // Raycast-style: find all enemies along the line
        RaycastHit2D[] hits = Physics2D.BoxCastAll(
            origin, new Vector2(lineWidth, 0.1f),
            Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg,
            direction, range);

        foreach (var hit in hits)
        {
            var damageable = hit.collider.GetComponent<Damageable>();
            if (damageable != null && damageable.DamageTeam == Damageable.Team.Enemy)
            {
                // Deal ability damage
                damageable.ReceiveDamage(new DamageInfo
                {
                    Amount = abilityData.damage,
                    Type = DamageInfo.DamageType.Physical,
                    Source = gameObject,
                });

                // Pull enemy toward Raa(w)r
                StartCoroutine(PullEnemy(hit.collider.transform));

                // Apply stun (slow to 0%)
                var statusEffects = hit.collider.GetComponent<StatusEffectManager>();
                if (statusEffects != null)
                {
                    statusEffects.ApplyEffect(
                        StatusEffectManager.EffectType.Slow, 1f, stunDuration);
                }
            }
        }
    }

    private void SpawnTendrilVisual(Vector2 origin, Vector2 direction, float range)
    {
        // Create a stretched sprite along the line that fades quickly
        var tendrilObj = new GameObject("TendrilVFX");
        Vector2 midpoint = origin + direction * (range * 0.5f);
        tendrilObj.transform.position = midpoint;

        // Rotate to face the direction
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        tendrilObj.transform.rotation = Quaternion.Euler(0f, 0f, angle);

        // Stretch along X to cover the range
        tendrilObj.transform.localScale = new Vector3(range, lineWidth * 1.5f, 1f);

        var sr = tendrilObj.AddComponent<SpriteRenderer>();
        sr.sprite = tendrilSprite;
        sr.color = new Color(0.6f, 0.15f, 0.3f, 0.7f);
        sr.sortingOrder = 4;

        // Fade and destroy
        var fader = tendrilObj.AddComponent<SpriteFader>();
        fader.Init(0.35f);
    }

    private IEnumerator PullEnemy(Transform enemy)
    {
        float elapsed = 0f;
        float maxPullTime = 0.4f;
        Vector2 startPos = enemy.position;

        while (elapsed < maxPullTime && enemy != null)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / maxPullTime;
            Vector2 targetPos = Vector2.Lerp(startPos, transform.position, t);
            // Don't pull inside Raa(w)r — stop 1 unit away
            float distToRaawr = Vector2.Distance(targetPos, transform.position);
            if (distToRaawr < 1.2f) break;

            enemy.position = targetPos;
            yield return null;
        }
    }
}
