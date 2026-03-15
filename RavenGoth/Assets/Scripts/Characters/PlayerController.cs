using UnityEngine;

/// <summary>
/// Handles player movement (WASD), dash (Space), and facing direction (mouse aim).
/// Requires Rigidbody2D on the same GameObject.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterData characterData;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;

    private bool _isDashing;
    private float _dashTimeRemaining;
    private float _dashCooldownRemaining;
    private Vector2 _dashDirection;

    private Vector3 _baseScale;
    private float _idleAnimTimer;

    public CharacterData CharacterData => characterData;
    public bool IsDashing => _isDashing;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.freezeRotation = true;
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _baseScale = transform.localScale;
    }

    private void Update()
    {
        HandleDashCooldown();
        HandleDashInput();
        HandleFacing();
        HandleIdleAnimation();
    }

    private void FixedUpdate()
    {
        if (_isDashing)
        {
            _rb.linearVelocity = _dashDirection * characterData.dashSpeed;
            _dashTimeRemaining -= Time.fixedDeltaTime;
            if (_dashTimeRemaining <= 0f)
            {
                _isDashing = false;
            }
        }
        else
        {
            Vector2 moveInput = InputManager.Instance.MoveInput.normalized;
            _rb.linearVelocity = moveInput * characterData.moveSpeed;
        }
    }

    private void HandleDashInput()
    {
        if (InputManager.Instance.DashPressed && _dashCooldownRemaining <= 0f && !_isDashing)
        {
            Vector2 moveInput = InputManager.Instance.MoveInput.normalized;
            if (moveInput.sqrMagnitude < 0.01f)
            {
                Vector2 toMouse = ((Vector2)(InputManager.Instance.AimWorldPosition - transform.position)).normalized;
                moveInput = toMouse;
            }

            _dashDirection = moveInput;
            _isDashing = true;
            _dashTimeRemaining = characterData.dashDuration;
            _dashCooldownRemaining = characterData.dashCooldown;
        }
    }

    private void HandleDashCooldown()
    {
        if (_dashCooldownRemaining > 0f)
        {
            _dashCooldownRemaining -= Time.deltaTime;
        }
    }

    private void HandleFacing()
    {
        if (_spriteRenderer != null)
        {
            Vector3 aimPos = InputManager.Instance.AimWorldPosition;
            _spriteRenderer.flipX = aimPos.x < transform.position.x;
        }
    }

    private void HandleIdleAnimation()
    {
        if (_rb.linearVelocity.sqrMagnitude < 0.1f && !_isDashing)
        {
            _idleAnimTimer += Time.deltaTime * 2f;
            float stretch = 1f + Mathf.Sin(_idleAnimTimer) * 0.03f;
            float squash = 1f - Mathf.Sin(_idleAnimTimer) * 0.03f;
            transform.localScale = new Vector3(
                _baseScale.x * squash,
                _baseScale.y * stretch,
                _baseScale.z
            );
        }
        else
        {
            _idleAnimTimer = 0f;
            transform.localScale = _baseScale;
        }
    }
}
