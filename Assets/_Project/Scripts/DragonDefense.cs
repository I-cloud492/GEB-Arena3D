using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(EnemyAnimationController))]
public class DragonDefense : MonoBehaviour
{
    [Header("Defense Settings")]
    [SerializeField, Range(0f, 1f)]
    private float defenseChance = 0.2f;

    [SerializeField, Min(0f)]
    private float defenseCooldown = 5f;

    [SerializeField, Min(0f)]
    private float defenseDuration = 1.5f;

    [SerializeField, Min(0f)]
    private float actionLockDuration = 2f;

    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;

    [SerializeField]
    private EnemyAnimationController enemyAnimationController;

    [Header("Debug")]
    [SerializeField] private bool showDebugLogs = true;

    private float defenseEndTime;
    private float actionLockEndTime;
    private float nextDefenseTime;

    public bool IsDefending =>
        isActiveAndEnabled &&
        enemyHealth != null &&
        !enemyHealth.IsDead &&
        Time.time < defenseEndTime;

    public bool IsActionLocked =>
        isActiveAndEnabled &&
        enemyHealth != null &&
        !enemyHealth.IsDead &&
        Time.time < actionLockEndTime;

    private void Awake()
    {
        if (enemyHealth == null)
        {
            enemyHealth = GetComponent<EnemyHealth>();
        }

        if (enemyAnimationController == null)
        {
            enemyAnimationController =
                GetComponent<EnemyAnimationController>();
        }
    }

    public bool TryBlockDamage()
    {
        if (!isActiveAndEnabled ||
            enemyHealth == null ||
            enemyHealth.IsDead ||
            enemyAnimationController == null)
        {
            return false;
        }

        // Block additional hits during active defense.
        if (IsDefending)
        {
            if (showDebugLogs)
            {
                Debug.Log(
                    "Dragon blocked incoming damage!",
                    this
                );
            }

            return true;
        }

        // Do not start another defense during recovery.
        if (IsActionLocked)
            return false;

        // Do not interrupt an attack animation.
        if (enemyAnimationController.IsPlayingAttack)
            return false;

        // Check defense cooldown.
        if (Time.time < nextDefenseTime)
            return false;

        // Check defense probability.
        if (defenseChance <= 0f)
            return false;

        if (defenseChance < 1f &&
            Random.value >= defenseChance)
        {
            return false;
        }

        // Start defense animation.
        if (!enemyAnimationController.PlayDefendAnimation())
            return false;

        defenseEndTime =
            Time.time + defenseDuration;

        actionLockEndTime =
            Time.time + Mathf.Max(
                actionLockDuration,
                defenseDuration
            );

        nextDefenseTime =
            Time.time + defenseCooldown;

        if (showDebugLogs)
        {
            Debug.Log(
                "Dragon defense activated!",
                this
            );
        }

        return true;
    }

    private void OnDisable()
    {
        defenseEndTime = 0f;
        actionLockEndTime = 0f;
        nextDefenseTime = 0f;
    }
}
