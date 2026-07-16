using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SimplePlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField, Min(0f)] private float moveSpeed = 5f;
    [SerializeField, Min(0f)] private float acceleration = 18f;
    [SerializeField, Min(0f)] private float deceleration = 24f;
    [SerializeField] private float gravity = -20f;
    [SerializeField] private bool lockCursorOnStart = true;

    [Header("Mouse Look")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField, Min(0.001f)] private float mouseSensitivity = 0.12f;
    [SerializeField, Range(0f, 0.2f)] private float mouseSmoothTime = 0.035f;
    [SerializeField, Range(1f, 89f)] private float maxPitchAngle = 80f;

    private CharacterController characterController;

    private Vector3 horizontalVelocity;
    private Vector3 horizontalVelocitySmoothDamp;
    private Vector3 verticalVelocity;

    private Vector2 smoothedMouseDelta;
    private Vector2 mouseDeltaSmoothDamp;

    private float cameraPitch;
    private bool controlsEnabled = true;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (lockCursorOnStart)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    private void Update()
    {
        if (!controlsEnabled)
            return;

        if (characterController == null || !characterController.enabled || !gameObject.activeInHierarchy)
            return;

        HandleLook();
        HandleMovement();
    }

    public void SetControlsEnabled(bool value)
    {
        controlsEnabled = value;

        if (!value)
        {
            horizontalVelocity = Vector3.zero;
            horizontalVelocitySmoothDamp = Vector3.zero;
            smoothedMouseDelta = Vector2.zero;
            mouseDeltaSmoothDamp = Vector2.zero;
        }
    }

    public void ResetVelocity()
    {
        horizontalVelocity = Vector3.zero;
        horizontalVelocitySmoothDamp = Vector3.zero;
        verticalVelocity = Vector3.zero;
    }

    private void HandleMovement()
    {
        Vector2 input = ReadMovementInput();
        Vector3 targetHorizontalVelocity = (transform.right * input.x + transform.forward * input.y) * moveSpeed;

        float smoothTime = input.sqrMagnitude > 0.001f
            ? 1f / Mathf.Max(acceleration, 0.001f)
            : 1f / Mathf.Max(deceleration, 0.001f);

        horizontalVelocity = Vector3.SmoothDamp(
            horizontalVelocity,
            targetHorizontalVelocity,
            ref horizontalVelocitySmoothDamp,
            smoothTime
        );

        if (characterController.isGrounded && verticalVelocity.y < 0f)
        {
            verticalVelocity.y = -2f;
        }

        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 motion = (horizontalVelocity + verticalVelocity) * Time.deltaTime;
        characterController.Move(motion);
    }

    private Vector2 ReadMovementInput()
    {
        if (Keyboard.current == null)
            return Vector2.zero;

        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            input.y += 1f;

        if (Keyboard.current.sKey.isPressed)
            input.y -= 1f;

        if (Keyboard.current.dKey.isPressed)
            input.x += 1f;

        if (Keyboard.current.aKey.isPressed)
            input.x -= 1f;

        return Vector2.ClampMagnitude(input, 1f);
    }

    private void HandleLook()
    {
        if (cameraTransform == null || Mouse.current == null)
            return;

        Vector2 rawMouseDelta = Mouse.current.delta.ReadValue();

        smoothedMouseDelta = Vector2.SmoothDamp(
            smoothedMouseDelta,
            rawMouseDelta,
            ref mouseDeltaSmoothDamp,
            mouseSmoothTime
        );

        float yaw = smoothedMouseDelta.x * mouseSensitivity;
        float pitch = smoothedMouseDelta.y * mouseSensitivity;

        transform.Rotate(Vector3.up * yaw);

        cameraPitch -= pitch;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxPitchAngle, maxPitchAngle);

        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }
}
