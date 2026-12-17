using UnityEngine;
using Omission.Player;

[DisallowMultipleComponent]
public class Enemy_Perception : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private float playerTargetHeight = 1.2f;

    [Header("Detection")]
    [SerializeField] private Transform eyePoint;
    [SerializeField] private float sightRange = 15f;
    [SerializeField] private float fieldOfView = 90f;
    [SerializeField] private LayerMask sightBlockingLayers = Physics.DefaultRaycastLayers;

    [Header("Debug")]
    [SerializeField] private bool showSightRay = true;

    public Transform PlayerTransform => playerTransform;
    public PlayerHealth PlayerHealth => playerHealth;

    private void Awake()
    {
        if (playerHealth == null && playerTransform != null)
            playerHealth = playerTransform.GetComponentInParent<PlayerHealth>();
    }

    public bool PlayerInView()
    {
        if (playerTransform == null || (playerHealth != null && playerHealth.IsDead))
            return false;

        Vector3 direction = playerTransform.position + Vector3.up * playerTargetHeight - getEyePosition();
        if (direction.sqrMagnitude > sightRange * sightRange)
            return false;

        return Vector3.Angle(transform.forward, direction) <= fieldOfView / 2f && HasLineOfSight();
    }

    // Hits recheck obstruction without repeating the detection cone or range checks.
    public bool HasLineOfSight()
    {
        if (playerTransform == null)
            return false;

        Vector3 from = getEyePosition();
        Vector3 to = playerTransform.position + Vector3.up * playerTargetHeight;
        Vector3 ray = to - from;
        bool blocked = Physics.Raycast(from, ray.normalized, out RaycastHit hit, ray.magnitude, sightBlockingLayers, QueryTriggerInteraction.Ignore)
                       && !hit.transform.IsChildOf(playerTransform);

        if (showSightRay)
            Debug.DrawRay(from, blocked ? hit.point - from : ray, blocked ? Color.red : Color.green);

        return !blocked;
    }

    Vector3 getEyePosition()
    {
        return eyePoint != null ? eyePoint.position : transform.position;
    }
}
