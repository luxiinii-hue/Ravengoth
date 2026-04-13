using UnityEngine;

/// <summary>
/// Attach to any GameObject that can receive damage.
/// Bridges between the collision/projectile system and CharacterBase/EnemyBase health.
/// </summary>
public class Damageable : MonoBehaviour
{
    public enum Team { Player, Enemy, Neutral }

    [SerializeField] private Team team = Team.Enemy;
    public Team DamageTeam => team;

    public event System.Action<DamageInfo> OnDamageReceived;
    public event System.Action OnDestroyed;

    private CharacterBase _characterBase;

    private void Awake()
    {
        _characterBase = GetComponent<CharacterBase>();
    }

    public void ReceiveDamage(DamageInfo info)
    {
        // Don't damage same team
        if (info.Source != null)
        {
            var sourceDamageable = info.Source.GetComponent<Damageable>();
            if (sourceDamageable != null && sourceDamageable.team == team)
                return;
        }

        if (_characterBase != null)
        {
            _characterBase.TakeDamage(info.Amount);
        }

        OnDamageReceived?.Invoke(info);

        // Floating damage numbers
        if (DamageNumbers.Instance != null)
        {
            var numType = (team == Team.Player)
                ? DamageNumberType.PlayerDamage
                : DamageNumberType.Normal;
            DamageNumbers.Instance.Spawn(transform.position, info.Amount, numType);
        }

        // Player hit game feel
        if (team == Team.Player)
        {
            GameFeel.OnPlayerHit();
        }

        // Handle lifesteal: heal the source
        if (info.LifestealRatio > 0f && info.Source != null)
        {
            var sourceChar = info.Source.GetComponent<CharacterBase>();
            if (sourceChar != null)
            {
                sourceChar.Heal(info.Amount * info.LifestealRatio);

                // Show heal number on source
                if (DamageNumbers.Instance != null)
                {
                    DamageNumbers.Instance.Spawn(info.Source.transform.position,
                        info.Amount * info.LifestealRatio, DamageNumberType.Heal);
                }
            }
        }
    }
}
