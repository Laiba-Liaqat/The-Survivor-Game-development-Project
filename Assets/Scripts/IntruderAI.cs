using UnityEngine;
using UnityEngine.AI;

public class IntruderAI : MonoBehaviour
{
    [Header("Movement & Threat")]
    public float moveSpeed = 2.5f;
    public float grabDistance = 1.6f;
    public float postEscapeCooldown = 2.5f;

    [Header("Vision Cone")]
    public float viewDistance = 10f;
    [Range(15f, 180f)]
    public float viewAngle = 90f;
    public float eyeHeight = 1.4f;
    public float loseSightMemory = 2.5f;
    public LayerMask obstacleMask;

    [Header("Animation")]
    public Animator animator;

    private Transform player;
    private NavMeshAgent agent;
    private float stunTimer;
    private float alertTimer;
    private bool wasDecisionActive;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        if (agent != null)
        {
            agent.speed = moveSpeed;
            agent.stoppingDistance = Mathf.Max(0.5f, grabDistance * 0.75f);
        }
    }

    private void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    private void Update()
    {
        if (player == null) return;

        bool decisionActive = GameManager.I != null && GameManager.I.isDecisionActive;

        if (wasDecisionActive && !decisionActive && stunTimer <= 0f)
        {
            stunTimer = postEscapeCooldown;
            alertTimer = 0f;
        }
        wasDecisionActive = decisionActive;

        if (decisionActive)
        {
            StopMovement();
            SetSpeedParam(0f);
            return;
        }

        if (stunTimer > 0f)
        {
            stunTimer -= Time.unscaledDeltaTime;
            StopMovement();
            SetSpeedParam(0f);
            return;
        }

        Vector3 toPlayer = player.position - transform.position;
        toPlayer.y = 0f;
        float distance = toPlayer.magnitude;

        if (CanSeePlayer())
        {
            alertTimer = loseSightMemory;
        }
        else if (alertTimer > 0f)
        {
            alertTimer -= Time.deltaTime;
        }

        bool hasTarget = alertTimer > 0f || distance <= grabDistance;

        if (!hasTarget)
        {
            StopMovement();
            SetSpeedParam(0f);
            return;
        }

        if (distance > grabDistance)
        {
            MoveTowardPlayer(toPlayer);
        }
        else
        {
            StopMovement();
            SetSpeedParam(0f);

            if (GameManager.I != null && !GameManager.I.isDecisionActive)
            {
                GameManager.I.StartDecision(this);
            }
        }
    }

    private bool CanSeePlayer()
    {
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 targetPoint = player.position + Vector3.up * eyeHeight;
        Vector3 dirToTarget = targetPoint - origin;
        float distance = dirToTarget.magnitude;

        if (distance > viewDistance) return false;

        Vector3 flatDir = new Vector3(dirToTarget.x, 0f, dirToTarget.z).normalized;
        Vector3 flatForward = new Vector3(transform.forward.x, 0f, transform.forward.z).normalized;

        if (flatDir.sqrMagnitude > 0.001f && flatForward.sqrMagnitude > 0.001f)
        {
            float angle = Vector3.Angle(flatForward, flatDir);
            if (angle > viewAngle * 0.5f) return false;
        }

        // Check if a wall or obstacle blocks line of sight
        if (Physics.Raycast(origin, dirToTarget.normalized, out RaycastHit hit, distance, obstacleMask))
        {
            if (hit.transform != player && !hit.transform.IsChildOf(player))
            {
                return false;
            }
        }

        return true;
    }

    private void MoveTowardPlayer(Vector3 toPlayer)
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = false;
            agent.speed = moveSpeed;
            agent.SetDestination(player.position);
            SetSpeedParam(agent.velocity.magnitude > 0.1f ? moveSpeed : 0f);
        }
        else
        {
            Vector3 dir = toPlayer.normalized;
            transform.position += dir * moveSpeed * Time.deltaTime;

            if (dir.sqrMagnitude > 0.001f)
            {
                Quaternion targetRot = Quaternion.LookRotation(dir);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, 10f * Time.deltaTime);
            }

            SetSpeedParam(moveSpeed);
        }
    }

    private void StopMovement()
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
        }
    }

    public void Stun(float duration)
    {
        stunTimer = Mathf.Max(stunTimer, duration);
        alertTimer = 0f;
        StopMovement();
        SetSpeedParam(0f);
    }

    private void SetSpeedParam(float speedValue)
    {
        if (animator != null)
        {
            animator.SetFloat("Speed", speedValue);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Vector3 origin = transform.position + Vector3.up * eyeHeight;
        Vector3 forward = transform.forward;
        forward.y = 0f;
        if (forward.sqrMagnitude < 0.001f) forward = Vector3.forward;
        forward.Normalize();

        float halfAngle = viewAngle * 0.5f;
        Vector3 leftBoundary = Quaternion.Euler(0f, -halfAngle, 0f) * forward;
        Vector3 rightBoundary = Quaternion.Euler(0f, halfAngle, 0f) * forward;

        Gizmos.color = new Color(1f, 0.85f, 0.1f, 0.9f);
        Gizmos.DrawRay(origin, leftBoundary * viewDistance);
        Gizmos.DrawRay(origin, rightBoundary * viewDistance);

        int segments = 24;
        Vector3 prevPoint = origin + leftBoundary * viewDistance;
        for (int i = 1; i <= segments; i++)
        {
            float t = (float)i / segments;
            float currentAngle = Mathf.Lerp(-halfAngle, halfAngle, t);
            Vector3 dir = Quaternion.Euler(0f, currentAngle, 0f) * forward;
            Vector3 nextPoint = origin + dir * viewDistance;
            Gizmos.DrawLine(prevPoint, nextPoint);
            prevPoint = nextPoint;
        }

        // Grab radius indicator
        Gizmos.color = new Color(1f, 0.25f, 0.25f, 0.8f);
        Gizmos.DrawWireSphere(transform.position + Vector3.up * 0.2f, grabDistance);
    }
}