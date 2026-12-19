using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAnimationController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private InputActionAsset inputActions;

    [Header("Settings")]
    [SerializeField] private float movementThreshold = 0.1f;

    private InputAction moveAction;
    private InputAction sprintAction;

    private static readonly int IsMovingHash =
        Animator.StringToHash("IsMoving");

    private static readonly int IsRunningHash =
        Animator.StringToHash("IsRunning");

    private static readonly int Attack01Hash =
    Animator.StringToHash("Attack01");

    private static readonly int Attack02Hash =
        Animator.StringToHash("Attack02");

    private int attackCount = 0;

    private PlayerHealth playerHealth;

    private static readonly int GetHitHash =
        Animator.StringToHash("GetHit");

    private static readonly int IsDeadHash =
        Animator.StringToHash("IsDead");


    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }

        playerHealth = GetComponent<PlayerHealth>();

        if (inputActions == null)
        {
            inputActions =
                Resources.Load<InputActionAsset>("PlayerControls");
        }

        if (inputActions == null)
        {
            Debug.LogError("PlayerControls InputActionAsset not found.");
            enabled = false;
            return;
        }

        moveAction = inputActions.FindAction("Player/Move");
        sprintAction = inputActions.FindAction("Player/Sprint");

        if (animator == null ||
            moveAction == null ||
            sprintAction == null)
        {
            Debug.LogError("PlayerAnimationController references missing.");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        sprintAction?.Enable();

        if (playerHealth != null)
        {
            playerHealth.OnDamaged += HandleDamaged;
            playerHealth.OnDied += HandleDied;
        }
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        sprintAction?.Disable();

        if (playerHealth != null)
        {
            playerHealth.OnDamaged -= HandleDamaged;
            playerHealth.OnDied -= HandleDied;
        }
    }

    private void Update()
    {
        if (animator == null) return;

        if (playerHealth != null && playerHealth.IsDead)
        {
            animator.SetBool(IsMovingHash, false);
            animator.SetBool(IsRunningHash, false);
            return;
        }

        Vector2 moveInput = moveAction.ReadValue<Vector2>();

        bool isMoving =
            moveInput.sqrMagnitude >
            movementThreshold * movementThreshold;

        bool isRunning =
            isMoving && sprintAction.IsPressed();

        animator.SetBool(IsMovingHash, isMoving);
        animator.SetBool(IsRunningHash, isRunning);
    }

    public void PlayAttackAnimation()
    {
       
        if (animator == null) return;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        attackCount++;

        animator.ResetTrigger(Attack01Hash);
        animator.ResetTrigger(Attack02Hash);

        if (attackCount % 2 == 1)
        {
            animator.SetTrigger(Attack01Hash);
        }
        else
        {
            animator.SetTrigger(Attack02Hash);
        }
    }

    private void HandleDamaged()
    {
        if (animator == null)
            return;

        animator.SetTrigger(GetHitHash);
    }

    private void HandleDied()
    {
        if (animator == null)
            return;

        animator.ResetTrigger(GetHitHash);
        animator.ResetTrigger(Attack01Hash);
        animator.ResetTrigger(Attack02Hash);

        animator.SetBool(IsMovingHash, false);
        animator.SetBool(IsRunningHash, false);
        animator.SetBool(IsDeadHash, true);
    }

}
