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
    [SerializeField] private GameObject teleportVFXPrefab;

    private bool _canRecast;
    private float _recastTimer;
    private Vector3 _originalPosition;
    private float _cooldownAfterRecast;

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
        // TODO: Spawn VFX at old and new positions
        transform.position = position;
    }
}
