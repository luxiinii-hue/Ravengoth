using UnityEngine;

/// <summary>
/// Simple enemy AI: Idle, Chase, Attack states.
/// Moves toward the player using Rigidbody2D velocity.
/// Respects StatusEffectManager slow if present.
/// </summary>
[RequireComponent(typeof(EnemyBase), typeof(Rigidbody2D))]
public class EnemyAI : MonoBehaviour
{
    private enum State { Idle, Chase, Attack }

    private EnemyBase _enemy;
    private Rigidbody2D _rb;
    private StatusEffectManager _statusEffects;
    private SpriteRenderer _spriteRenderer;
    private Transform _target;
    private State _state = State.Idle;

    public void Initialize(Transform target)
    {
        _target = target;
    }

    private void Awake()
    {
        _enemy = GetComponent<EnemyBase>();
        _rb = GetComponent<Rigidbody2D>();
        _statusEffects = GetComponent<StatusEffectManager>();
        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (!_enemy.IsAlive || _target == null)
        {
            _rb.linearVelocity = Vector2.zero;
            return;
        }

        float distToTarget = Vector2.Distance(transform.position, _target.position);

        switch (_enemy.Data.behaviorType)
        {
            case EnemyBehaviorType.Chaser:
            case EnemyBehaviorType.Swarm:
                UpdateChaser(distToTarget);
                break;
            case EnemyBehaviorType.Wanderer:
                UpdateWanderer(distToTarget);
                break;
            default:
                UpdateChaser(distToTarget);
                break;
        }

        // Face movement direction
        if (_spriteRenderer != null && _rb.linearVelocity.x != 0f)
        {
            _spriteRenderer.flipX = _rb.linearVelocity.x < 0f;
        }
    }

    private void UpdateChaser(float distToTarget)
    {
        if (distToTarget <= _enemy.Data.attackRange)
        {
            _state = State.Attack;
            _rb.linearVelocity = Vector2.zero;
        }
        else
        {
            _state = State.Chase;
            MoveTowardTarget();
        }
    }

    private void UpdateWanderer(float distToTarget)
    {
        if (distToTarget <= _enemy.Data.detectionRange)
        {
            UpdateChaser(distToTarget);
        }
        else
        {
            _state = State.Idle;
            _rb.linearVelocity = Vector2.zero;
        }
    }

    private void MoveTowardTarget()
    {
        Vector2 direction = ((Vector2)_target.position - (Vector2)transform.position).normalized;
        float speed = _enemy.Data.moveSpeed;

        if (_statusEffects != null)
            speed *= _statusEffects.MoveSpeedMultiplier;

        _rb.linearVelocity = direction * speed;
    }
}
