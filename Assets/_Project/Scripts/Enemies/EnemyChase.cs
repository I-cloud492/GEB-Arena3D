using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyChase : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform playerTarget;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float stopDistance = 1.5f;

    [Header("Update Settings")]
    [SerializeField] private float destinationUpdateInterval = 0.2f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = false;

    private NavMeshAgent agent;
    private EnemyHealth enemyHealth;

    private float nextDestinationUpdateTime;
    private bool wasChasing;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyHealth = GetComponent<EnemyHealth>();

        if (playerTarget == null)
        {
            Debug.LogError(
                "EnemyChase: Player Target is missing."
            );

            enabled = false;
            return;
        }

        if (agent != null)
        {
            agent.stoppingDistance = stopDistance;
        }
    }

    private void Update()
    {
        if (agent == null || !agent.isOnNavMesh)
            return;

        if (enemyHealth != null && enemyHealth.IsDead)
        {
            StopChasing();
            return;
        }

        float distanceToPlayer = Vector3.Distance(
            transform.position,
            playerTarget.position
        );

        if (distanceToPlayer <= detectionRange)
        {
            if (!wasChasing)
            {
                wasChasing = true;

                if (showDebugLogs)
                    Debug.Log("Enemy started chasing Player.");
            }

            agent.isStopped = false;

            if (Time.time >= nextDestinationUpdateTime)
            {
                agent.SetDestination(playerTarget.position);

                nextDestinationUpdateTime =
                    Time.time + destinationUpdateInterval;
            }
        }
        else
        {
            StopChasing();
        }
    }

    private void StopChasing()
    {
        if (agent != null && agent.isOnNavMesh)
        {
            agent.isStopped = true;
            agent.ResetPath();
        }

        if (wasChasing)
        {
            wasChasing = false;

            if (showDebugLogs)
                Debug.Log("Enemy stopped chasing Player.");
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position,
            detectionRange
        );

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(
            transform.position,
            stopDistance
        );
    }
}
