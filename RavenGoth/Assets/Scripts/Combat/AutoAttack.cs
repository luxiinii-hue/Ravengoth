using UnityEngine;

/// <summary>
/// Continuously fires projectiles toward the mouse cursor at the character's attack rate.
/// </summary>
public class AutoAttack : MonoBehaviour
{
    [SerializeField] private ProjectileData projectileData;
    [SerializeField] private Transform firePoint;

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
    }
}
