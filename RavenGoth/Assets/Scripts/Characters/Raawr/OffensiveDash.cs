using UnityEngine;
using System.Collections;
using System.Collections.Generic;

/// <summary>
/// E ability: Dash in aimed direction, pulling enemies hit along the path
/// into a clump at the dash endpoint. Combos with Q (pull) then E (clump) then auto (cleave).
/// </summary>
public class OffensiveDash : AbilityBase
{
    [SerializeField] private float dashDistance = 5f;
    [SerializeField] private float dashDuration = 0.25f;
    [SerializeField] private float pullRadius = 2f;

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

        // Collect enemies along dash path
        var caughtEnemies = new List<Transform>();
        float elapsed = 0f;

        while (elapsed < dashDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / dashDuration);
            Vector2 currentPos = Vector2.Lerp(startPos, endPos, t);
            rb.MovePosition(currentPos);

            // Check for enemies near current position
            var nearby = AreaOfEffect.FindInRadius(currentPos, pullRadius, Damageable.Team.Enemy);
            foreach (var target in nearby)
            {
                if (!caughtEnemies.Contains(target.transform))
                {
                    caughtEnemies.Add(target.transform);

                    // Deal damage on grab
                    target.ReceiveDamage(new DamageInfo
                    {
                        Amount = abilityData.damage,
                        Type = DamageInfo.DamageType.Physical,
                        Source = gameObject,
                    });
                }
            }

            // Move caught enemies along with the dash
            foreach (var enemy in caughtEnemies)
            {
                if (enemy != null)
                {
                    enemy.position = Vector2.Lerp(enemy.position, currentPos, 0.3f);
                }
            }

            yield return null;
        }

        // Final: group all caught enemies at dash endpoint
        foreach (var enemy in caughtEnemies)
        {
            if (enemy != null)
            {
                // Scatter slightly so they don't all stack on one pixel
                Vector2 offset = Random.insideUnitCircle * 0.5f;
                enemy.position = endPos + offset;
            }
        }
    }
}
