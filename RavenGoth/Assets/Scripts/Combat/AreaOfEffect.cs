using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Static utility for dealing AoE damage / finding targets in an area.
/// </summary>
public static class AreaOfEffect
{
    private static readonly Collider2D[] _hitBuffer = new Collider2D[64];

    /// <summary>
    /// Deal damage to all Damageables within radius of a point.
    /// Returns list of hit Damageables.
    /// </summary>
    public static List<Damageable> DamageInRadius(
        Vector2 center, float radius, DamageInfo info, Damageable.Team ignoreTeam)
    {
        var hits = new List<Damageable>();
        int count = Physics2D.OverlapCircleNonAlloc(center, radius, _hitBuffer);

        for (int i = 0; i < count; i++)
        {
            var damageable = _hitBuffer[i].GetComponent<Damageable>();
            if (damageable != null && damageable.DamageTeam != ignoreTeam)
            {
                damageable.ReceiveDamage(info);
                hits.Add(damageable);
            }
        }
        return hits;
    }

    /// <summary>
    /// Find all Damageables in radius (no damage applied).
    /// </summary>
    public static List<Damageable> FindInRadius(
        Vector2 center, float radius, Damageable.Team targetTeam)
    {
        var results = new List<Damageable>();
        int count = Physics2D.OverlapCircleNonAlloc(center, radius, _hitBuffer);

        for (int i = 0; i < count; i++)
        {
            var damageable = _hitBuffer[i].GetComponent<Damageable>();
            if (damageable != null && damageable.DamageTeam == targetTeam)
            {
                results.Add(damageable);
            }
        }
        return results;
    }

    /// <summary>
    /// Find all Damageables in a frontal arc.
    /// </summary>
    public static List<Damageable> FindInArc(
        Vector2 origin, Vector2 forward, float radius, float arcDegrees,
        Damageable.Team targetTeam)
    {
        var results = new List<Damageable>();
        int count = Physics2D.OverlapCircleNonAlloc(origin, radius, _hitBuffer);
        float halfArc = arcDegrees * 0.5f;

        for (int i = 0; i < count; i++)
        {
            var damageable = _hitBuffer[i].GetComponent<Damageable>();
            if (damageable == null || damageable.DamageTeam != targetTeam) continue;

            Vector2 toTarget = ((Vector2)_hitBuffer[i].transform.position - origin).normalized;
            float angle = Vector2.Angle(forward, toTarget);

            if (angle <= halfArc)
            {
                results.Add(damageable);
            }
        }
        return results;
    }
}
