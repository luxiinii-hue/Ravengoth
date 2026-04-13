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

    [Header("VFX")]
    [SerializeField] private Sprite[] supernovaFrames; // Effects/Aiza/Supernova/Supernova_R_0-13
    [SerializeField] private Sprite warningSprite;      // reuse first supernova frame or a circle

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

        // Show warning circle — growing pulse during windup
        GameObject warning = null;
        if (warningCirclePrefab != null)
        {
            warning = Instantiate(warningCirclePrefab, transform.position, Quaternion.identity);
            warning.transform.localScale = Vector3.one * radius * 2f;
        }
        else if (warningSprite != null)
        {
            // Use sprite-based warning: pulsing expanding ring
            warning = new GameObject("SupernovaWarning");
            warning.transform.position = transform.position;
            var sr = warning.AddComponent<SpriteRenderer>();
            sr.sprite = warningSprite;
            sr.color = new Color(1f, 0.6f, 0.2f, 0.25f);
            sr.sortingOrder = 2;
        }

        // Windup — Aiza can still move during this, warning follows
        float windupElapsed = 0f;
        while (windupElapsed < windupDuration)
        {
            windupElapsed += Time.deltaTime;

            // Warning follows Aiza and pulses
            if (warning != null)
            {
                warning.transform.position = transform.position;
                float pulse = 1f + Mathf.Sin(windupElapsed * 8f) * 0.1f;
                float grow = Mathf.Lerp(0.5f, 1f, windupElapsed / windupDuration);
                warning.transform.localScale = Vector3.one * radius * 2f * pulse * grow;
            }

            yield return null;
        }

        // BOOM — ultimate feel
        GameFeel.OnUltimateActivated();

        // SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.supernova);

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

        // Animated supernova explosion VFX
        if (supernovaFrames != null && supernovaFrames.Length > 0)
        {
            AbilityVFX.Spawn(supernovaFrames, transform.position, fps: 16f,
                scale: radius * 1.2f, sortingOrder: 7);
        }

        // Expanding flash ring for extra punch
        if (supernovaFrames != null && supernovaFrames.Length > 0)
        {
            AbilityVFX.SpawnExpandingFlash(supernovaFrames[0], transform.position,
                1f, radius * 2.5f, 0.5f, new Color(1f, 0.7f, 0.2f, 0.5f), 6);
        }

        // Clean up warning
        if (warning != null)
        {
            Destroy(warning);
        }
    }
}
