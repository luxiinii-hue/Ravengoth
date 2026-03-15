using UnityEngine;
using System.Collections;

/// <summary>
/// R ultimate: After a 1.2s windup (with visible warning circle),
/// deals massive AoE damage in a large radius around Aiza.
/// Damage scales with Star Dust stacks.
/// </summary>
public class Supernova : AbilityBase
{
    [SerializeField] private float windupDuration = 1.2f;
    [SerializeField] private GameObject warningCirclePrefab;
    [SerializeField] private GameObject explosionVFXPrefab;

    private StarDustPassive _starDust;

    protected override void Awake()
    {
        base.Awake();
        _starDust = GetComponent<StarDustPassive>();
    }

    protected override void Execute()
    {
        StartCoroutine(SupernovaRoutine());
    }

    private IEnumerator SupernovaRoutine()
    {
        float radius = abilityData.radius;

        // Show warning circle
        GameObject warning = null;
        if (warningCirclePrefab != null)
        {
            warning = Instantiate(warningCirclePrefab, transform.position, Quaternion.identity);
            warning.transform.localScale = Vector3.one * radius * 2f;
        }

        // Windup — Aiza can still move during this
        yield return new WaitForSeconds(windupDuration);

        // BOOM
        float damageMultiplier = _starDust != null ? _starDust.BonusDamageMultiplier : 1f;

        var damageInfo = new DamageInfo
        {
            Amount = abilityData.damage * damageMultiplier,
            Type = DamageInfo.DamageType.Magical,
            Source = gameObject,
        };

        // Damage at Aiza's current position (she may have moved during windup)
        AreaOfEffect.DamageInRadius(
            transform.position, radius, damageInfo, Damageable.Team.Player);

        // Spawn explosion VFX
        if (explosionVFXPrefab != null)
        {
            var vfx = Instantiate(explosionVFXPrefab, transform.position, Quaternion.identity);
            Destroy(vfx, 2f);
        }

        // Clean up warning
        if (warning != null)
        {
            Destroy(warning);
        }
    }
}
