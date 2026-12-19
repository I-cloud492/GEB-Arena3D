using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform target;
    [SerializeField] private InputActionAsset inputActions;

    [Header("Camera Settings")]
    [SerializeField] private float distance = 5f;
    [SerializeField] private float height = 1.6f;
    [SerializeField] private float mouseSensitivity = 0.12f;
    [SerializeField] private float positionSmoothTime = 0.06f;

    [Header("Vertical Rotation")]
    [SerializeField] private float minPitch = -30f;
    [SerializeField] private float maxPitch = 65f;

    [Header("Camera Collision")]
    [SerializeField] private LayerMask collisionLayers = ~0;
    [SerializeField] private float collisionRadius = 0.25f;
    [SerializeField] private float collisionOffset = 0.15f;
    [SerializeField] private float collisionSmoothSpeed = 12f;

    private InputAction lookAction;

    private float yaw;
    private float pitch = 15f;
    private float currentDistance;

    private Vector3 smoothVelocity;

    private void Awake()
    {
        if (target == null || inputActions == null)
        {
            Debug.LogError(
                "Camera target or Input Actions is missing."
            );
            enabled = false;
            return;
        }

        lookAction = inputActions.FindAction("Player/Look");

        if (lookAction == null)
        {
            Debug.LogError("Player/Look action not found.");
            enabled = false;
        }
    }

    private void OnEnable()
    {
        lookAction?.Enable();
    }

    private void OnDisable()
    {
        lookAction?.Disable();

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void Start()
    {
        yaw = target.eulerAngles.y;
        currentDistance = distance;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        UpdateCameraPosition(true);
    }

    // Prepare the gameplay camera
    // before switching from the title camera.
    public void PrepareCameraPosition()
    {
        yaw = target.eulerAngles.y;
        currentDistance = distance;
        smoothVelocity = Vector3.zero;

        UpdateCameraPosition(true);
    }

    private void LateUpdate()
    {
        Vector2 lookInput = lookAction.ReadValue<Vector2>();

        yaw += lookInput.x * mouseSensitivity;
        pitch -= lookInput.y * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        UpdateCameraPosition(false);
    }

    private void UpdateCameraPosition(bool instant)
    {
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);

        Vector3 pivot = target.position + Vector3.up * height;
        Vector3 backward = -(rotation * Vector3.forward);

        float targetDistance = distance;

        if (Physics.SphereCast(
            pivot,
            collisionRadius,
            backward,
            out RaycastHit hit,
            distance,
            collisionLayers,
            QueryTriggerInteraction.Ignore))
        {
            targetDistance = Mathf.Max(
                0.1f,
                hit.distance - collisionRadius - collisionOffset
            );
        }

        if (instant)
        {
            currentDistance = targetDistance;
        }
        else
        {
            currentDistance = Mathf.Lerp(
                currentDistance,
                targetDistance,
                collisionSmoothSpeed * Time.deltaTime
            );
        }

        Vector3 desiredPosition =
            pivot + backward * currentDistance;

        if (instant)
        {
            transform.position = desiredPosition;
        }
        else
        {
            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref smoothVelocity,
                positionSmoothTime
            );
        }

        transform.rotation = rotation;
    }
}
