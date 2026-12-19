using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("Attack Settings")]
    [SerializeField] private float attackDamage = 15f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float attackAngle = 120f;

    [Header("Dragon Attack Selection")]
    [SerializeField] private bool useDragonAttackSelection = false;
    [SerializeField] private float biteAttackRange = 3f;

    [Header("Dragon Scream Damage")]
    [SerializeField] private bool useScreamDamage = false;
    [SerializeField] private float screamDamage = 10f;
    [SerializeField] private float screamDamageRange = 5f;

    [Header("Animation")]
    [SerializeField]
    private EnemyAnimationController enemyAnimationController;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private PlayerHealth playerHealth;
    private Transform playerTarget;
    private EnemyHealth enemyHealth;

    // Enemy sound effects.
    private EnemyAudio enemyAudio;

    private float nextAttackTime;
    private bool attackPending;

    private bool screamPending;

    private void Awake()
    {
        enemyHealth = GetComponent<EnemyHealth>();

        // Get the existing EnemyAudio component.
        enemyAudio = GetComponent<EnemyAudio>();

        if (enemyAnimationController == null)
        {
            enemyAnimationController =
                GetComponent<EnemyAnimationController>();
        }
    }

    public void SetTarget(PlayerHealth target)
    {
        playerHealth = target;

        playerTarget = target != null
            ? target.transform
            : null;
    }

    public void TryAttack()
    {
        if (!CanAttackTarget())
            return;

        if (Time.time < nextAttackTime)
            return;

        if (!IsTargetInRange())
            return;

        nextAttackTime = Time.time + attackCooldown;

        // An attack has started, but damage is delayed.
        attackPending = true;

        // Dragon distance-based attack selection.
        if (useDragonAttackSelection)
        {
            Vector3 direction =
                playerTarget.position - transform.position;

            direction.y = 0f;

            float distance = direction.magnitude;

            if (distance <= biteAttackRange)
            {
                // Attack02: Dragon bite attack.
                enemyAnimationController?.PlayAttackAnimation(2);

                // Play the Dragon bite attack roar.
                enemyAudio?.PlayBiteRoarSFX();

                if (showDebugLogs)
                {
                    Debug.Log(
                        "Dragon bite attack selected.",
                        this
                    );
                }
            }
            else
            {
                // Attack01: Dragon fire breath attack.
                // Fire breath damage is handled by particle collision.
                attackPending = false;

                enemyAnimationController?.PlayAttackAnimation(1);

                if (showDebugLogs)
                {
                    Debug.Log(
                        "Dragon fire breath attack selected.",
                        this
                    );
                }
            }
        }
        else
        {
            // Keep the original alternating attack behavior.
            enemyAnimationController?.PlayAttackAnimation();
        }

        if (showDebugLogs)
        {
            Debug.Log("Enemy attack animation started.", this);
        }
    }

    // Called by the Animation Event at the hit frame.
    public void ApplyAttackDamage()
    {
        if (!attackPending)
            return;

        // Prevent multiple hits from the same attack.
        attackPending = false;

        if (!CanAttackTarget())
            return;

        // Play the normal enemy attack sound.
        // The sound also plays when the attack misses.
        if (!useDragonAttackSelection)
        {
            enemyAudio?.PlayAttackSFX();
        }

        // Recheck the target position at the hit moment.
        if (!IsTargetInRange())
        {
            if (showDebugLogs)
                Debug.Log("Enemy attack missed.", this);

            return;
        }

        // Recheck the Dragon bite damage range.
        if (useDragonAttackSelection)
        {
            Vector3 direction =
                playerTarget.position - transform.position;

            direction.y = 0f;

            float distance = direction.magnitude;

            if (distance > biteAttackRange)
            {
                if (showDebugLogs)
                {
                    Debug.Log(
                        "Dragon bite attack missed.",
                        this
                    );
                }

                return;
            }

            // Play the Dragon bite impact sound
            // only when the attack successfully hits.
            enemyAudio?.PlayBiteImpactSFX();
        }

        playerHealth.TakeDamage(attackDamage);

        if (showDebugLogs)
        {
            Debug.Log(
                $"Enemy attacked Player! Damage: {attackDamage}",
                this
            );
        }
    }

    // Prepare damage for the Dragon scream attack.
    public void PrepareScreamAttack()
    {
        if (!useScreamDamage)
            return;

        // Clear any remaining normal attack damage.
        attackPending = false;

        screamPending = CanAttackTarget();
    }

    // Called by the Animation Event at the scream hit frame.

    // Called by the Animation Event at the scream hit frame.
    public void ApplyScreamDamage()
    {
        if (!useScreamDamage || !screamPending)
            return;

        // Prevent multiple hits from the same scream attack.
        screamPending = false;

        if (!CanAttackTarget())
            return;

        // Play the Dragon scream sound.
        // The sound also plays when the scream misses.
        enemyAudio?.PlayScreamSFX();

        // Recheck the target position at the hit moment.
        Vector3 direction =
            playerTarget.position - transform.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > screamDamageRange)
        {
            if (showDebugLogs)
            {
                Debug.Log(
                    "Dragon scream attack missed.",
                    this
                );
            }

            return;
        }

        playerHealth.TakeDamage(screamDamage);

        if (showDebugLogs)
        {
            Debug.Log(
                $"Dragon scream hit Player! Damage: {screamDamage}",
                this
            );
        }
    }


    // Clear pending scream damage when the attack ends.
    public void CancelScreamAttack()
    {
        screamPending = false;
    }

    private bool CanAttackTarget()
    {
        return playerHealth != null &&
               playerTarget != null &&
               !playerHealth.IsDead &&
               (enemyHealth == null || !enemyHealth.IsDead);
    }

    private bool IsTargetInRange()
    {
        Vector3 direction =
            playerTarget.position - transform.position;

        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > attackRange ||
            distance < 0.001f)
            return false;

        float angle = Vector3.Angle(
            transform.forward,
            direction.normalized
        );

        return angle <= attackAngle * 0.5f;
    }

    private void OnDisable()
    {
        attackPending = false;
        screamPending = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireSphere(
            transform.position,
            attackRange
        );

        // Dragon bite damage range.
        if (useDragonAttackSelection)
        {
            Gizmos.color = Color.yellow;

            Gizmos.DrawWireSphere(
                transform.position,
                biteAttackRange
            );
        }

        // Dragon scream damage range.
        if (useScreamDamage)
        {
            Gizmos.color = Color.magenta;

            Gizmos.DrawWireSphere(
                transform.position,
                screamDamageRange
            );
        }
    }
}
