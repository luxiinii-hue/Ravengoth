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

        // Handle lifesteal: heal the source
        if (info.LifestealRatio > 0f && info.Source != null)
        {
            var sourceChar = info.Source.GetComponent<CharacterBase>();
            if (sourceChar != null)
            {
                sourceChar.Heal(info.Amount * info.LifestealRatio);
            }
        }
    }
}
