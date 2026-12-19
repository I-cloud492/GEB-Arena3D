using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyFSM : MonoBehaviour
{
    public enum EnemyState
    {
        Idle,
        Patrol,
        Chase,
        Attack,
        Return
    }

    [Header("References")]
    [SerializeField] private Transform playerTarget;

    [Header("Detection")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 1.8f;
    [SerializeField] private float loseTargetRange = 12f;

    [Header("Movement")]
    [SerializeField] private float returnStoppingDistance = 0.3f;
    [SerializeField] private float destinationUpdateInterval = 0.2f;
    [SerializeField] private float rotationSpeed = 8f;

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolStoppingDistance = 0.3f;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    [SerializeField]
    private EnemyState currentState = EnemyState.Idle;

    private NavMeshAgent agent;
    private EnemyHealth enemyHealth;
    private EnemyAttack enemyAttack;
    private PlayerHealth playerHealth;

    // Dragon Attack Rotation Lock
    [SerializeField] private bool lockRotationDuringAttack = false;
    private EnemyAnimationController enemyAnimationController;

    [Header("Close Range Rotation")]
    [SerializeField] private bool useCloseRangeRotationLimit = false;
    [SerializeField] private float closeRangeDistance = 4f;
    [SerializeField] private float maxRotationTime = 1.5f;
    [SerializeField] private float rotationPauseDuration = 1f;

    private float closeRangeRotationTimer = 0f;

    [Header("Close Range Reposition")]
    [SerializeField] private bool useCloseRangeReposition = false;
    [SerializeField] private float repositionTargetDistance = 6f;
    [SerializeField] private float repositionMaxDuration = 2.5f;
    [SerializeField] private float repositionCooldown = 3f;

    private bool isRepositioning;
    private float repositionEndTime;
    private float nextRepositionTime;

    [Header("Dragon Scream Attack")]
    [SerializeField] private bool useScreamAttack = false;
    [SerializeField] private float screamDetectionRange = 5f;
    [SerializeField] private float screamRequiredTime = 2f;
    [SerializeField] private float screamCooldown = 10f;

    private float screamCloseTimer;
    private float nextScreamTime;
    private bool wasScreamPlaying;

    [Header("Dragon Attack Recovery")]
    [SerializeField] private bool useAttackRecovery = false;
    [SerializeField] private float attackRecoveryDuration = 1.5f;

    private bool wasAttackPlaying;
    private bool isAttackRecovering;
    private float attackRecoveryEndTime;

    // Dragon Defense
    private DragonDefense dragonDefense;
    private bool wasDefenseLocked;

    private Vector3 spawnPosition;
    private float nextDestinationUpdateTime;
    private int currentPatrolIndex;

    public EnemyState CurrentState => currentState;

    private bool HasPatrolPoints =>
        patrolPoints != null &&
        patrolPoints.Length > 0;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        enemyHealth = GetComponent<EnemyHealth>();
        enemyAttack = GetComponent<EnemyAttack>();
        dragonDefense = GetComponent<DragonDefense>();
        enemyAnimationController = GetComponent<EnemyAnimationController>();

        if (playerTarget == null)
        {
            Debug.LogError(
                "EnemyFSM: Player Target is missing.",
                this
            );

            enabled = false;
            return;
        }

        playerHealth =
            playerTarget.GetComponent<PlayerHealth>();

        if (enemyAttack != null && playerHealth != null)
        {
            enemyAttack.SetTarget(playerHealth);
        }

        spawnPosition = transform.position;
    }

    private void Start()
    {
        if (!agent.isOnNavMesh)
        {
            Debug.LogError(
                "EnemyFSM: Enemy is not on a NavMesh.",
                this
            );

            enabled = false;
            return;
        }

        ChangeState(
            HasPatrolPoints
                ? EnemyState.Patrol
                : EnemyState.Idle,
            true
        );
    }

    private void Update()
    {
        if (!agent.isOnNavMesh)
            return;

        if (enemyHealth != null && enemyHealth.IsDead)
        {

            enemyAttack?.CancelScreamAttack();

            agent.isStopped = true;
            agent.ResetPath();
            return;
        }

        // Dragon scream close range timer.
        if (useScreamAttack)
        {
            Vector3 screamDirection =
                playerTarget.position - transform.position;

            screamDirection.y = 0f;

            float screamDistance = screamDirection.magnitude;

            if (playerHealth != null &&
                !playerHealth.IsDead &&
                !wasScreamPlaying &&
                Time.time >= nextScreamTime &&
                (currentState == EnemyState.Chase ||
                 currentState == EnemyState.Attack) &&
                screamDistance <= screamDetectionRange)
            {
                screamCloseTimer += Time.deltaTime;

                screamCloseTimer = Mathf.Min(
                    screamCloseTimer,
                    screamRequiredTime
                );
            }
            else
            {
                screamCloseTimer = 0f;
            }
        }

        // Dragon defense action lock.
        if (dragonDefense != null &&
            dragonDefense.IsActionLocked)
        {
            agent.isStopped = true;

            if (!wasDefenseLocked)
            {
                agent.ResetPath();
                agent.velocity = Vector3.zero;
                wasDefenseLocked = true;

                isRepositioning = false;
            }

            return;
        }

        // Restore the previous FSM behavior after defense.
        if (wasDefenseLocked)
        {
            wasDefenseLocked = false;

            ChangeState(currentState, true);

            nextDestinationUpdateTime = 0f;
        }

        // Dragon attack action lock.
        if (lockRotationDuringAttack &&
            enemyAnimationController != null &&
            enemyAnimationController.IsPlayingAttack)
        {
            if (useAttackRecovery)
            {
                wasAttackPlaying = true;
            }

            agent.isStopped = true;
            return;
        }

        // Dragon attack recovery.
        if (useAttackRecovery)
        {
            // Start recovery after the attack animation ends.
            if (wasAttackPlaying)
            {
                wasAttackPlaying = false;
                isAttackRecovering = true;

                attackRecoveryEndTime =
                    Time.time + attackRecoveryDuration;

                isRepositioning = false;

                agent.isStopped = true;
                agent.ResetPath();
                agent.velocity = Vector3.zero;

                closeRangeRotationTimer = 0f;
                screamCloseTimer = 0f;

                if (showDebugLogs)
                {
                    Debug.Log(
                        "Dragon attack recovery started.",
                        this
                    );
                }
            }

            // Lock movement, rotation and attacks during recovery.
            if (isAttackRecovering)
            {
                agent.isStopped = true;
                screamCloseTimer = 0f;

                if (Time.time < attackRecoveryEndTime &&
                    (playerHealth == null || !playerHealth.IsDead))
                {
                    return;
                }

                // Restore FSM behavior after recovery.
                isAttackRecovering = false;

                ChangeState(currentState, true);

                nextDestinationUpdateTime = 0f;

                if (showDebugLogs)
                {
                    Debug.Log(
                        "Dragon attack recovery finished.",
                        this
                    );
                }
            }
        }

        if (useScreamAttack &&
            enemyAnimationController != null &&
            !enemyAnimationController.IsPlayingAttack &&
            playerHealth != null &&
            !playerHealth.IsDead &&
            screamCloseTimer >= screamRequiredTime &&
            Time.time >= nextScreamTime)
        {
            if (enemyAnimationController.PlayScreamAnimation())
            {
                // Prepare scream damage.
                enemyAttack?.PrepareScreamAttack();

                isRepositioning = false;

                agent.isStopped = true;
                agent.ResetPath();
                agent.velocity = Vector3.zero;

                closeRangeRotationTimer = 0f;
                screamCloseTimer = 0f;

                wasScreamPlaying = true;

                if (showDebugLogs)
                {
                    Debug.Log(
                        "Dragon scream attack started.",
                        this
                    );
                }

                return;
            }
        }

        // Dragon reposition movement.
        if (isRepositioning)
        {
            if (currentState != EnemyState.Attack ||
                (playerHealth != null && playerHealth.IsDead) ||
                Time.time >= repositionEndTime ||
                (!agent.pathPending &&
                 (!agent.hasPath ||
                  agent.remainingDistance <= 0.3f)))
            {
                isRepositioning = false;

                agent.isStopped = true;
                agent.ResetPath();

                closeRangeRotationTimer = 0f;

                // Start cooldown after reposition movement.
                nextRepositionTime =
                    Time.time + repositionCooldown;

                ChangeState(currentState, true);
            }

            return;
        }

        float distanceToPlayer = Vector3.Distance(
            transform.position,
            playerTarget.position
        );

        if (playerHealth != null && playerHealth.IsDead)
        {
            if (currentState == EnemyState.Chase ||
                currentState == EnemyState.Attack)
            {
                ChangeState(EnemyState.Return);
            }
        }

        switch (currentState)
        {
            case EnemyState.Idle:
                UpdateIdle(distanceToPlayer);
                break;

            case EnemyState.Patrol:
                UpdatePatrol(distanceToPlayer);
                break;

            case EnemyState.Chase:
                UpdateChase(distanceToPlayer);
                break;

            case EnemyState.Attack:
                UpdateAttack(distanceToPlayer);
                break;

            case EnemyState.Return:
                UpdateReturn(distanceToPlayer);
                break;
        }
    }

    private bool CanDetectPlayer(float distance)
    {
        return playerHealth != null &&
               !playerHealth.IsDead &&
               distance <= detectionRange;
    }

    private void UpdateIdle(float distance)
    {
        if (CanDetectPlayer(distance))
        {
            ChangeState(EnemyState.Chase);
        }
    }

    private void UpdatePatrol(float distance)
    {
        if (CanDetectPlayer(distance))
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        if (!HasPatrolPoints)
        {
            ChangeState(EnemyState.Idle);
            return;
        }

        Transform point = patrolPoints[currentPatrolIndex];

        if (point == null)
        {
            AdvancePatrolPoint();
            return;
        }

        if (!agent.pathPending &&
            !agent.hasPath &&
            !agent.isStopped)
        {
            UpdateDestination(point.position);
            return;
        }

        if (!agent.pathPending &&
            agent.hasPath &&
            agent.remainingDistance <= patrolStoppingDistance)
        {
            AdvancePatrolPoint();
        }
    }

    private void AdvancePatrolPoint()
    {
        currentPatrolIndex =
            (currentPatrolIndex + 1) % patrolPoints.Length;

        agent.ResetPath();
        nextDestinationUpdateTime = 0f;
    }

    private void UpdateChase(float distance)
    {
        if (playerHealth != null && playerHealth.IsDead)
        {
            ChangeState(EnemyState.Return);
            return;
        }

        if (distance > loseTargetRange)
        {
            ChangeState(EnemyState.Return);
            return;
        }

        if (distance <= attackRange)
        {
            ChangeState(EnemyState.Attack);
            return;
        }

        UpdateDestination(playerTarget.position);
    }

    private void UpdateAttack(float distance)
    {
        if (playerHealth != null && playerHealth.IsDead)
        {
            ChangeState(EnemyState.Return);
            return;
        }

        if (distance > loseTargetRange)
        {
            ChangeState(EnemyState.Return);
            return;
        }

        if (distance > attackRange + 0.3f)
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        // Dragon close range reposition.
        if (useCloseRangeReposition &&
            distance <= closeRangeDistance &&
            Time.time >= nextRepositionTime)
        {
            Vector3 directionToPlayer =
                playerTarget.position - transform.position;

            directionToPlayer.y = 0f;

            float angleToPlayer = Vector3.Angle(
                transform.forward,
                directionToPlayer
            );

            if (directionToPlayer.sqrMagnitude > 0.001f &&
                angleToPlayer > 20f)
            {
                Vector3 moveDirection =
                    -directionToPlayer.normalized;

                float moveDistance = Mathf.Max(
                    repositionTargetDistance -
                    directionToPlayer.magnitude,
                    0.5f
                );

                Vector3 destination =
                    transform.position +
                    moveDirection * moveDistance;

                nextRepositionTime =
                    Time.time + repositionCooldown;

                if (NavMesh.SamplePosition(
                    destination,
                    out NavMeshHit hit,
                    1.5f,
                    agent.areaMask))
                {
                    NavMeshPath path = new NavMeshPath();

                    if (agent.CalculatePath(hit.position, path) &&
                        path.status == NavMeshPathStatus.PathComplete &&
                        Vector3.Distance(
                            transform.position,
                            hit.position
                        ) > 0.5f)
                    {
                        agent.stoppingDistance = 0.3f;
                        agent.isStopped = false;

                        if (agent.SetPath(path))
                        {
                            isRepositioning = true;

                            repositionEndTime =
                                Time.time + repositionMaxDuration;

                            closeRangeRotationTimer = 0f;

                            return;
                        }

                        agent.isStopped = true;
                        agent.ResetPath();
                    }
                }
            }
        }

        // Dragon close range rotation limit.
        if (useCloseRangeRotationLimit &&
            distance <= closeRangeDistance)
        {
            closeRangeRotationTimer += Time.deltaTime;

            if (closeRangeRotationTimer <= maxRotationTime)
            {
                FacePlayer();
            }

            if (closeRangeRotationTimer >=
                maxRotationTime + rotationPauseDuration)
            {
                closeRangeRotationTimer = 0f;
            }
        }
        else
        {
            closeRangeRotationTimer = 0f;

            FacePlayer();
        }

        if (enemyAttack != null)
        {
            enemyAttack.TryAttack();
        }
    }

    private void UpdateReturn(float distance)
    {
        if (CanDetectPlayer(distance))
        {
            ChangeState(EnemyState.Chase);
            return;
        }

        float distanceToSpawn = Vector3.Distance(
            transform.position,
            spawnPosition
        );

        if (distanceToSpawn <= returnStoppingDistance)
        {
            ChangeState(
                HasPatrolPoints
                    ? EnemyState.Patrol
                    : EnemyState.Idle
            );
            return;
        }

        UpdateDestination(spawnPosition);
    }

    private void UpdateDestination(Vector3 destination)
    {
        if (Time.time < nextDestinationUpdateTime)
            return;

        if (agent.isOnNavMesh)
        {
            agent.SetDestination(destination);
        }

        nextDestinationUpdateTime =
            Time.time + destinationUpdateInterval;
    }

    private void FacePlayer()
    {
        Vector3 direction =
            playerTarget.position - transform.position;

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRotation =
            Quaternion.LookRotation(direction);

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRotation,
            rotationSpeed * Time.deltaTime
        );
    }

    private void ChangeState(
        EnemyState newState,
        bool force = false
    )
    {
        if (!force && currentState == newState)
            return;

        EnemyState previousState = currentState;
        currentState = newState;

        // Reset close range rotation timer.
        closeRangeRotationTimer = 0f;

        // Reset reposition state.
        isRepositioning = false;

        if (agent.isOnNavMesh)
        {
            switch (newState)
            {
                case EnemyState.Idle:
                case EnemyState.Attack:
                    agent.isStopped = true;
                    agent.ResetPath();
                    break;

                case EnemyState.Patrol:
                    agent.stoppingDistance =
                        patrolStoppingDistance;
                    agent.isStopped = false;
                    agent.ResetPath();
                    nextDestinationUpdateTime = 0f;
                    break;

                case EnemyState.Chase:
                    agent.stoppingDistance = attackRange;
                    agent.isStopped = false;
                    nextDestinationUpdateTime = 0f;
                    break;

                case EnemyState.Return:
                    agent.stoppingDistance =
                        returnStoppingDistance;
                    agent.isStopped = false;
                    nextDestinationUpdateTime = 0f;
                    break;
            }
        }

        if (showDebugLogs)
        {
            Debug.Log(
                $"Enemy FSM: {previousState} -> {newState}",
                this
            );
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
            attackRange
        );

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(
            transform.position,
            loseTargetRange
        );

        // Dragon scream detection range.
        if (useScreamAttack)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);

            Gizmos.DrawWireSphere(
                transform.position,
                screamDetectionRange
            );
        }

        if (patrolPoints == null)
            return;

        Gizmos.color = Color.green;

        foreach (Transform point in patrolPoints)
        {
            if (point != null)
            {
                Gizmos.DrawWireSphere(
                    point.position,
                    0.3f
                );
            }
        }
    }
}
