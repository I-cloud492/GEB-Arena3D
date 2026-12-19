using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float rotationSpeed = 12f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 100f;

    private Vector3 horizontalVelocity;


    private float currentSpeed;

    [Header("Jump & Gravity")]
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private float groundedForce = -2f;

    private CharacterController controller;
    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction sprintAction;
    private PlayerHealth playerHealth;

    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        playerHealth = GetComponent<PlayerHealth>();

        InputActionAsset inputAsset =
            Resources.Load<InputActionAsset>("PlayerControls");

        if (inputAsset == null)
        {
            Debug.LogError("PlayerControls input asset not found.");
            enabled = false;
            return;
        }

        moveAction = inputAsset.FindAction("Player/Move");
        jumpAction = inputAsset.FindAction("Player/Jump");
        sprintAction = inputAsset.FindAction("Player/Sprint");

        if (moveAction == null ||
            jumpAction == null ||
            sprintAction == null)
        {
            Debug.LogError("Required player actions are missing.");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        moveAction?.Enable();
        jumpAction?.Enable();
        sprintAction?.Enable();
    }

    private void OnDisable()
    {
        moveAction?.Disable();
        jumpAction?.Disable();
        sprintAction?.Disable();
    }

    private void Update()
    {
        if (cameraTransform == null)
        {
            Debug.LogWarning("Camera Transform is not assigned.");
            return;
        }

        Vector2 input = moveAction.ReadValue<Vector2>();

        Vector3 forward = cameraTransform.forward;
        Vector3 right = cameraTransform.right;

        forward.y = 0f;
        right.y = 0f;

        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection =
            forward * input.y + right * input.x;

        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        bool grounded = controller.isGrounded;

        if (playerHealth != null && playerHealth.IsDead)
            return;

        if (grounded && verticalVelocity < 0f)
        {
            verticalVelocity = groundedForce;
        }

        if (grounded && jumpAction.WasPressedThisFrame())
        {
            verticalVelocity =
                Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        verticalVelocity += gravity * Time.deltaTime;

        float speed =
    sprintAction.IsPressed() ? sprintSpeed : moveSpeed;

        Vector3 targetVelocity = moveDirection * speed;

        float changeRate;

        // 이동 입력이 없으면 빠르게 정지
        if (moveDirection.sqrMagnitude < 0.01f)
        {
            changeRate = deceleration;
        }
        // 반대 방향으로 이동하면 빠르게 방향 전환
        else if (Vector3.Dot(horizontalVelocity, targetVelocity) < 0f)
        {
            changeRate = deceleration;
        }
        // 일반 이동 및 달리기 가속
        else
        {
            changeRate = acceleration;
        }

        horizontalVelocity = Vector3.MoveTowards(
            horizontalVelocity,
            targetVelocity,
            changeRate * Time.deltaTime
        );

        Vector3 velocity =
            horizontalVelocity +
            Vector3.up * verticalVelocity;

        controller.Move(velocity * Time.deltaTime);

        if (moveDirection.sqrMagnitude > 0.01f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }
    }
}
