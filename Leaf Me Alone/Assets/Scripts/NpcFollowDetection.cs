using UnityEngine;

public class NpcFollowDetection : MonoBehaviour
{
    [Header("Target")]
    [Tooltip("Drag your Player GameObject here.")]
    public Transform player;

    [Tooltip("Tag used to identify the player if Target is left empty.")]
    public string playerTag = "Player";

    [Header("Detection Settings")]
    [Tooltip("How far the NPC can detect the player.")]
    public float detectionRange = 12f;

    [Range(0f, 360f)]
    [Tooltip("Field of view angle in degrees (360 = detects in all directions).")]
    public float fieldOfViewAngle = 120f;

    [Tooltip("Require unobstructed line of sight (uses Raycast).")]
    public bool requireLineOfSight = true;

    [Tooltip("Height offset from NPC pivot for eye/raycast origin.")]
    public float eyeHeight = 1.5f;

    [Tooltip("Layers that block vision (like walls/obstacles). Leave as Everything or set up Obstacle layer.")]
    public LayerMask obstacleMask = ~0;

    [Header("Follow Settings")]
    [Tooltip("Movement speed while following the player.")]
    public float moveSpeed = 4f;

    [Tooltip("Turn speed toward the player.")]
    public float turnSpeed = 8f;

    [Tooltip("Stop moving once within this distance of the player.")]
    public float stoppingDistance = 1.5f;

    [Tooltip("Keep following for this many seconds after losing sight.")]
    public float loseSightMemoryDuration = 2f;

    private float lastSeenTimer = 0f;
    private bool hasDetectedPlayer = false;

    private void Start()
    {
        if (player == null && !string.IsNullOrEmpty(playerTag))
        {
            GameObject foundPlayer = GameObject.FindGameObjectWithTag(playerTag);
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }
    }

    private void Update()
    {
        if (player == null)
        {
            return;
        }

        if (CanSeePlayer())
        {
            hasDetectedPlayer = true;
            lastSeenTimer = loseSightMemoryDuration;
        }
        else if (hasDetectedPlayer)
        {
            lastSeenTimer -= Time.deltaTime;
            if (lastSeenTimer <= 0f)
            {
                hasDetectedPlayer = false;
            }
        }

        if (hasDetectedPlayer)
        {
            FollowPlayer();
        }
    }

    private bool CanSeePlayer()
    {
        Vector3 eyeOrigin = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPoint = player.position + Vector3.up * eyeHeight;
        Vector3 toPlayer = targetPoint - eyeOrigin;
        float distanceToPlayer = toPlayer.magnitude;

        if (distanceToPlayer > detectionRange)
        {
            return false;
        }

        Vector3 directionToPlayer = toPlayer.normalized;
        Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;
        Vector3 flatDirection = new Vector3(directionToPlayer.x, 0f, directionToPlayer.z).normalized;

        if (flatForward.sqrMagnitude > 0.001f && flatDirection.sqrMagnitude > 0.001f)
        {
            float angle = Vector3.Angle(flatForward, flatDirection);
            if (angle > fieldOfViewAngle * 0.5f)
            {
                return false;
            }
        }

        if (requireLineOfSight)
        {
            if (Physics.Raycast(eyeOrigin, directionToPlayer, out RaycastHit hit, distanceToPlayer, obstacleMask))
            {
                if (hit.transform != player && !hit.transform.IsChildOf(player))
                {
                    return false;
                }
            }
        }

        return true;
    }

    private void FollowPlayer()
    {
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction.sqrMagnitude <= stoppingDistance * stoppingDistance)
        {
            return;
        }

        Vector3 moveDirection = direction.normalized;

        Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);

        transform.position += moveDirection * moveSpeed * Time.deltaTime;
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 eyeOrigin = transform.position + Vector3.up * eyeHeight;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(eyeOrigin, detectionRange);

        Vector3 leftBoundary = Quaternion.Euler(0f, -fieldOfViewAngle * 0.5f, 0f) * transform.forward;
        Vector3 rightBoundary = Quaternion.Euler(0f, fieldOfViewAngle * 0.5f, 0f) * transform.forward;

        Gizmos.color = Color.cyan;
        Gizmos.DrawRay(eyeOrigin, leftBoundary * detectionRange);
        Gizmos.DrawRay(eyeOrigin, rightBoundary * detectionRange);
    }
}