using UnityEngine;
using System.Collections;

/// <summary>
/// Handles player movement (WASD), dash (Space), and facing direction (mouse aim).
/// Includes polished movement feel: squash-stretch, directional lean, dash VFX/SFX,
/// and hit reaction animation.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private CharacterData characterData;

    private Rigidbody2D _rb;
    private SpriteRenderer _spriteRenderer;
    private RagePassive _rage;
    private DashAfterimage _afterimage;
    private CharacterBase _characterBase;

    private bool _isDashing;
    private float _dashTimeRemaining;
    private float _dashCooldownRemaining;
    private Vector2 _dashDirection;

    private Vector3 _baseScale;
    private float _idleAnimTimer;

    // Hit reaction state
    private float _hitReactionTimer;
    private Color _originalColor = Color.white;

    public CharacterData CharacterData => characterData;
    public bool IsDashing => _isDashing;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.freezeRotation = true;
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        _spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        _rage = GetComponent<RagePassive>();
        _afterimage = GetComponent<DashAfterimage>();
        _characterBase = GetComponent<CharacterBase>();
        _baseScale = transform.localScale;
    }

    private void OnEnable()
    {
        if (_characterBase != null)
        {
            var damageable = GetComponent<Damageable>();
            if (damageable != null)
                damageable.OnDamageReceived += OnPlayerDamaged;
        }
    }

    private void OnDisable()
    {
        var damageable = GetComponent<Damageable>();
        if (damageable != null)
            damageable.OnDamageReceived -= OnPlayerDamaged;
    }

    private void Start()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.RegisterPlayer(this);
    }

    private void Update()
    {
        HandleDashCooldown();
        HandleDashInput();
        HandleFacing();
        HandleAnimation();
        HandleHitReaction();
    }

    private void FixedUpdate()
    {
        if (_isDashing)
        {
            _rb.linearVelocity = _dashDirection * characterData.dashSpeed;
            _dashTimeRemaining -= Time.fixedDeltaTime;
            if (_dashTimeRemaining <= 0f)
            {
                EndDash();
            }
        }
        else
        {
            Vector2 moveInput = InputManager.Instance.MoveInput.normalized;
            float speed = characterData.moveSpeed;
            if (_rage != null) speed *= _rage.MoveSpeedFromRage;
            _rb.linearVelocity = moveInput * speed;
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

            // Dash VFX: afterimage trail
            if (_afterimage != null) _afterimage.StartTrail();

            // Dash SFX
            if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
                AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.dashWhoosh, 0.15f);

            // Squash on dash start for explosive anticipation
            StartCoroutine(DashSquashStretch());
        }
    }

    private void EndDash()
    {
        _isDashing = false;
        if (_afterimage != null) _afterimage.StopTrail();
    }

    private IEnumerator DashSquashStretch()
    {
        // Quick squash in movement direction then snap back
        float elapsed = 0f;
        float duration = 0.08f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            // Squash on X (direction of travel), stretch on Y
            float squash = Mathf.Lerp(1.3f, 1f, t * t);
            float stretch = Mathf.Lerp(0.7f, 1f, t * t);
            transform.localScale = new Vector3(
                _baseScale.x * squash,
                _baseScale.y * stretch,
                _baseScale.z);
            yield return null;
        }
        transform.localScale = _baseScale;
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

    private void HandleAnimation()
    {
        if (_isDashing) return; // don't override dash squash

        float speed = _rb.linearVelocity.sqrMagnitude;

        if (speed < 0.1f)
        {
            // Idle: gentle breathing bob
            _idleAnimTimer += Time.deltaTime * 2f;
            float stretch = 1f + Mathf.Sin(_idleAnimTimer) * 0.03f;
            float squash = 1f - Mathf.Sin(_idleAnimTimer) * 0.03f;
            transform.localScale = new Vector3(
                _baseScale.x * squash,
                _baseScale.y * stretch,
                _baseScale.z);
        }
        else
        {
            // Running: subtle bounce cycle synced to speed
            _idleAnimTimer += Time.deltaTime * Mathf.Sqrt(speed) * 0.8f;
            float bounce = Mathf.Sin(_idleAnimTimer * 6f);

            // Vertical bounce (up-down bob while running)
            float yStretch = 1f + bounce * 0.025f;
            float xSquash = 1f - bounce * 0.02f;

            // Directional lean: tilt slightly in movement direction
            float lean = _rb.linearVelocity.x * 0.3f;
            lean = Mathf.Clamp(lean, -3f, 3f);

            transform.localScale = new Vector3(
                _baseScale.x * xSquash,
                _baseScale.y * yStretch,
                _baseScale.z);

            // Apply lean as slight Z rotation (rotates around sprite center)
            transform.rotation = Quaternion.Euler(0f, 0f, -lean);
        }
    }

    private void OnPlayerDamaged(DamageInfo info)
    {
        _hitReactionTimer = 0.12f;

        // Flash white briefly
        if (_spriteRenderer != null)
            _spriteRenderer.color = new Color(1f, 0.6f, 0.6f);

        // Scale punch — brief enlarge then snap back
        StartCoroutine(HitPunchScale());
    }

    private IEnumerator HitPunchScale()
    {
        float elapsed = 0f;
        float duration = 0.1f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            float punch = 1f + (1f - t) * 0.15f; // starts 15% bigger, settles
            transform.localScale = _baseScale * punch;
            yield return null;
        }
        transform.localScale = _baseScale;
    }

    private void HandleHitReaction()
    {
        if (_hitReactionTimer > 0f)
        {
            _hitReactionTimer -= Time.deltaTime;
            if (_hitReactionTimer <= 0f && _spriteRenderer != null)
            {
                _spriteRenderer.color = _originalColor;
            }
        }
    }
}
