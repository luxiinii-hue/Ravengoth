using UnityEngine;

/// <summary>
/// Smooth-follow camera for the gameplay scene.
/// Offsets toward the mouse cursor for "look-ahead" feel.
/// </summary>
public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothSpeed = 8f;
    [SerializeField] private float lookAheadFactor = 0.2f;
    [SerializeField] private Vector3 offset = new Vector3(0f, 0f, -10f);

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPos = target.position + offset;

        if (InputManager.Instance != null)
        {
            Vector3 aimWorld = InputManager.Instance.AimWorldPosition;
            Vector3 lookOffset = (aimWorld - target.position) * lookAheadFactor;
            lookOffset.z = 0f;
            desiredPos += lookOffset;
        }

        transform.position = Vector3.Lerp(transform.position, desiredPos, smoothSpeed * Time.deltaTime);
    }
}
