using UnityEngine;

/// <summary>
/// Deals damage to the player on contact.
/// Uses OnCollisionStay2D (not trigger) since enemies use solid colliders
/// for soft/pushable collision.
/// </summary>
public class ContactDamage : MonoBehaviour
{
    private EnemyBase _enemy;
    private float _damageCooldown;

    private void Awake()
    {
        _enemy = GetComponent<EnemyBase>();
    }

    private void Update()
    {
        if (_damageCooldown > 0f)
            _damageCooldown -= Time.deltaTime;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (_damageCooldown > 0f) return;
        if (!_enemy.IsAlive) return;

        var damageable = collision.gameObject.GetComponent<Damageable>();
        if (damageable == null || damageable.DamageTeam != Damageable.Team.Player) return;

        damageable.ReceiveDamage(new DamageInfo
        {
            Amount = _enemy.Data.contactDamage,
            Type = DamageInfo.DamageType.Physical,
            Source = gameObject,
        });

        _damageCooldown = _enemy.Data.attackCooldown;
    }
}
