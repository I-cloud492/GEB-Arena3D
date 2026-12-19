using UnityEngine;
using UnityEngine.AI;

public class EnemyAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private NavMeshAgent agent;

    [Header("Movement Animation")]
    [SerializeField] private float movingThreshold = 0.1f;
    [SerializeField] private float runningThreshold = 2.5f;

    [Header("Super Armor")]
    [SerializeField] private bool useSuperArmor = false;

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private static readonly int IsRunningHash =
        Animator.StringToHash("IsRunning");

    private static readonly int Attack01Hash =
        Animator.StringToHash("Attack01");

    private static readonly int Attack02Hash =
        Animator.StringToHash("Attack02");

    private static readonly int Attack01StateHash =
        Animator.StringToHash("Cactus_Attack01");

    private static readonly int Attack02StateHash =
        Animator.StringToHash("Cactus_Attack02");

    private static readonly int GetHitHash =
        Animator.StringToHash("GetHit");

    private static readonly int DieHash =
        Animator.StringToHash("Die");

    private static readonly int DefendHash =
        Animator.StringToHash("Defend");

    // Dragon Scream Attack
    private static readonly int ScreamHash =
        Animator.StringToHash("Scream");

    private static readonly int ScreamStateHash =
        Animator.StringToHash("Dragon_Scream");

    private bool hasScreamTrigger;

    private bool isDeadAnimation = false;
    private int attackCount = 0;

    private bool hasDefendTrigger;
    private int lastAttackRequestFrame = -1;

    public bool IsPlayingAttack
    {
        get
        {
            if (animator == null || isDeadAnimation)
                return false;

            // Protect an attack requested in this frame.
            if (lastAttackRequestFrame == Time.frameCount)
                return true;

            AnimatorStateInfo currentState =
                animator.GetCurrentAnimatorStateInfo(0);

            if (IsAttackState(currentState))
                return true;

            if (animator.IsInTransition(0))
            {
                AnimatorStateInfo nextState =
                    animator.GetNextAnimatorStateInfo(0);

                if (IsAttackState(nextState))
                    return true;
            }

            return false;
        }
    }

    private bool IsAttackState(AnimatorStateInfo state)
    {
        return state.shortNameHash == Attack01StateHash ||
               state.shortNameHash == Attack02StateHash ||
               state.shortNameHash == ScreamStateHash;
    }

    private void Awake()
    {
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (agent == null || animator == null)
        {
            Debug.LogError(
                "EnemyAnimationController: Missing references.",
                this
            );

            enabled = false;
            return;
        }

        foreach (AnimatorControllerParameter parameter
         in animator.parameters)
        {
            if (parameter.nameHash == DefendHash &&
                parameter.type ==
                AnimatorControllerParameterType.Trigger)
            {
                hasDefendTrigger = true;
            }

            if (parameter.nameHash == ScreamHash &&
                parameter.type ==
                AnimatorControllerParameterType.Trigger)
            {
                hasScreamTrigger = true;
            }
        }
    }

    private void Update()
    {
        if (isDeadAnimation)
            return;

        if (agent == null || !agent.isOnNavMesh)
            return;

        float speed = agent.velocity.magnitude;

        bool isMoving = speed > movingThreshold;
        bool isRunning = speed >= runningThreshold;

        animator.SetBool(IsMovingHash, isMoving);
        animator.SetBool(IsRunningHash, isRunning);
    }

    public void PlayAttackAnimation(int attackType = 0)
    {
        if (animator == null || isDeadAnimation)
            return;

        lastAttackRequestFrame = Time.frameCount;

        animator.ResetTrigger(Attack01Hash);
        animator.ResetTrigger(Attack02Hash);

        // Select Attack01 directly.
        if (attackType == 1)
        {
            animator.SetTrigger(Attack01Hash);
            return;
        }

        // Select Attack02 directly.
        if (attackType == 2)
        {
            animator.SetTrigger(Attack02Hash);
            return;
        }

        // Keep the original alternating attack behavior.
        attackCount++;

        if (attackCount % 2 == 1)
        {
            animator.SetTrigger(Attack01Hash);
        }
        else
        {
            animator.SetTrigger(Attack02Hash);
        }
    }

    // Dragon Scream Attack
    public bool PlayScreamAnimation()
    {
        if (animator == null ||
            isDeadAnimation ||
            !hasScreamTrigger ||
            IsPlayingAttack)
        {
            return false;
        }

        lastAttackRequestFrame = Time.frameCount;

        animator.ResetTrigger(GetHitHash);
        animator.ResetTrigger(Attack01Hash);
        animator.ResetTrigger(Attack02Hash);

        if (hasDefendTrigger)
        {
            animator.ResetTrigger(DefendHash);
        }

        animator.SetBool(IsMovingHash, false);
        animator.SetBool(IsRunningHash, false);

        animator.SetTrigger(ScreamHash);

        return true;
    }

    public bool PlayDefendAnimation()
    {
        if (animator == null ||
            isDeadAnimation ||
            !hasDefendTrigger ||
            IsPlayingAttack)
        {
            return false;
        }

        animator.ResetTrigger(GetHitHash);
        animator.ResetTrigger(Attack01Hash);
        animator.ResetTrigger(Attack02Hash);

        animator.SetBool(IsMovingHash, false);
        animator.SetBool(IsRunningHash, false);

        animator.SetTrigger(DefendHash);

        return true;
    }

    public void PlayGetHitAnimation()
    {
        if (animator == null || isDeadAnimation)
            return;

        // Super Armor: Prevent hit animation interruption.
        if (useSuperArmor)
            return;

        animator.SetTrigger(GetHitHash);
    }

    public void PlayDieAnimation()
    {
        if (animator == null || isDeadAnimation)
            return;

        isDeadAnimation = true;

        animator.ResetTrigger(GetHitHash);
        animator.ResetTrigger(Attack01Hash);
        animator.ResetTrigger(Attack02Hash);

        if (hasScreamTrigger)
        {
            animator.ResetTrigger(ScreamHash);
        }

        if (hasDefendTrigger)
        {
            animator.ResetTrigger(DefendHash);
        }

        animator.SetBool(IsMovingHash, false);
        animator.SetBool(IsRunningHash, false);

        animator.SetTrigger(DieHash);
    }
}
