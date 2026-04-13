using UnityEngine;

/// <summary>
/// Continuously fires projectiles toward the mouse cursor at the character's attack rate.
/// Supports optional muzzle flash VFX (animated sprite frames) and SFX on each shot.
/// </summary>
public class AutoAttack : MonoBehaviour
{
    [SerializeField] private ProjectileData projectileData;
    [SerializeField] private Transform firePoint;

    [Header("VFX")]
    [SerializeField] private Sprite[] muzzleFlashFrames;

    private CharacterBase _character;
    private float _attackTimer;

    private void Awake()
    {
        _character = GetComponent<CharacterBase>();
    }

    private void Update()
    {
        if (_character == null || !_character.IsAlive) return;

        _attackTimer -= Time.deltaTime;

        if (_attackTimer <= 0f)
        {
            Fire();
            _attackTimer = 1f / _character.Data.autoAttackRate;
        }
    }

    private void Fire()
    {
        Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;
        Vector2 aimWorld = InputManager.Instance.AimWorldPosition;
        Vector2 direction = ((Vector2)aimWorld - (Vector2)spawnPos).normalized;

        ProjectilePool.Instance.Get(projectileData, spawnPos, direction, gameObject);

        // Muzzle flash VFX (rotated to face fire direction)
        if (muzzleFlashFrames != null && muzzleFlashFrames.Length > 0)
        {
            var vfx = AbilityVFX.Spawn(muzzleFlashFrames, spawnPos, fps: 24f, scale: 0.8f);
            if (vfx != null)
            {
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                vfx.transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
        }

        // Auto-attack SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null
            && AudioManager.Instance.Data.lightningAutoAttack != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.lightningAutoAttack, 0.2f, 0.4f);
        }
    }
}
