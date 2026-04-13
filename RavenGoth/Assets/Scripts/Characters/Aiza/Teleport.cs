using UnityEngine;

/// <summary>
/// E ability: Teleport to cursor location. For 6 seconds after casting,
/// pressing E again teleports back to the original position.
/// After 6 seconds or after recasting, goes on full cooldown.
/// </summary>
public class Teleport : AbilityBase
{
    [SerializeField] private float recastWindow = 6f;
    [SerializeField] private float fullCooldown = 12f;

    [Header("VFX")]
    [SerializeField] private Sprite teleportFlashSprite; // reuse PassiveStar or a generic flash

    private bool _canRecast;
    private float _recastTimer;
    private Vector3 _originalPosition;

    protected override void Execute()
    {
        if (_canRecast)
        {
            // Recast: teleport back to original position
            TeleportTo(_originalPosition);
            _canRecast = false;
        }
        else
        {
            // First cast: teleport to cursor
            _originalPosition = transform.position;
            Vector3 target = InputManager.Instance.AimWorldPosition;
            target.z = transform.position.z;

            // Clamp to max range
            Vector3 offset = target - transform.position;
            if (offset.magnitude > abilityData.range)
            {
                target = transform.position + offset.normalized * abilityData.range;
            }

            TeleportTo(target);
            _canRecast = true;
            _recastTimer = recastWindow;
        }
    }

    protected override void OnUpdate()
    {
        if (_canRecast)
        {
            _recastTimer -= Time.deltaTime;
            if (_recastTimer <= 0f)
            {
                _canRecast = false;
            }
        }
    }

    private void TeleportTo(Vector3 position)
    {
        Vector3 oldPos = transform.position;

        // Teleport (also move Rigidbody2D to avoid physics override)
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.position = position;
            rb.linearVelocity = Vector2.zero;
        }
        transform.position = position;

        // SFX
        if (AudioManager.Instance != null && AudioManager.Instance.Data != null)
            AudioManager.Instance.PlaySFX(AudioManager.Instance.Data.teleport);

        // VFX: flash at origin (disappear) and destination (appear)
        if (teleportFlashSprite != null)
        {
            // Origin: expanding fade-out (vanish puff)
            AbilityVFX.SpawnExpandingFlash(teleportFlashSprite, oldPos,
                0.5f, 2.5f, 0.3f, new Color(0.5f, 0.3f, 1f, 0.6f), 5);

            // Destination: contracting bright flash (arrive)
            AbilityVFX.SpawnExpandingFlash(teleportFlashSprite, position,
                2f, 0.3f, 0.25f, new Color(0.7f, 0.5f, 1f, 0.7f), 5);
        }
    }
}
