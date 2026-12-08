using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// First-person camera using the Input System (keyboard/mouse and gamepad).
/// Attach to the Main Camera.
/// - With a CharacterController on the same object: walks on the ground with gravity, Space / South button jumps.
/// - Without one: flies freely, Space/E (or Right Trigger) up, Ctrl/Q (or Left Trigger) down.
/// Esc frees the cursor; click in the Game view to lock it again.
/// </summary>
public class FPSCamera : MonoBehaviour
{
    [Header("Look")]
    [SerializeField] float mouseSensitivity = 0.1f;   // degrees per pixel
    [SerializeField] float stickSensitivity = 150f;   // degrees per second at full tilt
    [SerializeField] float maxPitch = 85f;
    [SerializeField] bool invertY = false;

    [Header("Move")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintMultiplier = 2f;
    [SerializeField] float acceleration = 12f;

    [Header("Walking (needs a CharacterController)")]
    [SerializeField] float gravity = -9.81f;
    [SerializeField] float jumpHeight = 1.2f;

    InputAction moveAction;
    InputAction mouseLookAction;
    InputAction stickLookAction;
    InputAction verticalAction;
    InputAction sprintAction;
    InputAction jumpAction;
    InputAction unlockAction;
    InputAction lockAction;

    CharacterController controller;
    float yaw;
    float pitch;
    Vector3 velocity;      // smoothed movement velocity
    float verticalSpeed;   // gravity/jump, walking mode only

    void Awake()
    {
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w").With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a").With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow").With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow").With("Right", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick");

        mouseLookAction = new InputAction("MouseLook", InputActionType.Value, "<Mouse>/delta");
        stickLookAction = new InputAction("StickLook", InputActionType.Value, "<Gamepad>/rightStick");

        verticalAction = new InputAction("Vertical", InputActionType.Value);
        verticalAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Keyboard>/space").With("Negative", "<Keyboard>/leftCtrl");
        verticalAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Keyboard>/e").With("Negative", "<Keyboard>/q");
        verticalAction.AddCompositeBinding("1DAxis")
            .With("Positive", "<Gamepad>/rightTrigger").With("Negative", "<Gamepad>/leftTrigger");

        sprintAction = new InputAction("Sprint", InputActionType.Button, "<Keyboard>/leftShift");
        sprintAction.AddBinding("<Gamepad>/leftStickPress");

        jumpAction = new InputAction("Jump", InputActionType.Button, "<Keyboard>/space");
        jumpAction.AddBinding("<Gamepad>/buttonSouth");

        unlockAction = new InputAction("UnlockCursor", InputActionType.Button, "<Keyboard>/escape");
        lockAction = new InputAction("LockCursor", InputActionType.Button, "<Mouse>/leftButton");
    }

    void OnEnable()
    {
        foreach (var a in AllActions()) a.Enable();
    }

    void OnDisable()
    {
        foreach (var a in AllActions()) a.Disable();
    }

    void OnDestroy()
    {
        foreach (var a in AllActions()) a.Dispose();
    }

    InputAction[] AllActions() => new[]
    {
        moveAction, mouseLookAction, stickLookAction, verticalAction,
        sprintAction, jumpAction, unlockAction, lockAction
    };

    void Start()
    {
        controller = GetComponent<CharacterController>();

        Vector3 euler = transform.eulerAngles;
        yaw = euler.y;
        pitch = euler.x > 180f ? euler.x - 360f : euler.x;

        LockCursor(true);
    }

    void Update()
    {
        HandleCursor();
        if (Cursor.lockState == CursorLockMode.Locked)
            Look();
        Move();
    }

    void HandleCursor()
    {
        if (unlockAction.WasPressedThisFrame()) LockCursor(false);
        else if (lockAction.WasPressedThisFrame() && Cursor.lockState != CursorLockMode.Locked) LockCursor(true);
    }

    static void LockCursor(bool locked)
    {
        Cursor.lockState = locked ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !locked;
    }

    void Look()
    {
        // Mouse delta is already per-frame; stick is a rate, so scale by time.
        Vector2 delta = mouseLookAction.ReadValue<Vector2>() * mouseSensitivity
                      + stickLookAction.ReadValue<Vector2>() * stickSensitivity * Time.deltaTime;

        yaw += delta.x;
        pitch += invertY ? delta.y : -delta.y;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);
        transform.rotation = Quaternion.Euler(pitch, yaw, 0f);
    }

    void Move()
    {
        Vector2 input = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);
        float speed = moveSpeed * (sprintAction.IsPressed() ? sprintMultiplier : 1f);

        if (controller != null)
        {
            // Walking: move on the ground plane, ignore pitch.
            Vector3 target = Quaternion.Euler(0f, yaw, 0f) * new Vector3(input.x, 0f, input.y) * speed;
            velocity = Vector3.Lerp(velocity, target, acceleration * Time.deltaTime);

            if (controller.isGrounded)
            {
                verticalSpeed = -2f; // keep snapped to the ground
                if (jumpAction.WasPressedThisFrame())
                    verticalSpeed = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
            verticalSpeed += gravity * Time.deltaTime;

            controller.Move((velocity + Vector3.up * verticalSpeed) * Time.deltaTime);
        }
        else
        {
            // Flying: move where you look, plus up/down.
            Vector3 dir = transform.rotation * new Vector3(input.x, 0f, input.y)
                        + Vector3.up * verticalAction.ReadValue<float>();
            Vector3 target = Vector3.ClampMagnitude(dir, 1f) * speed;
            velocity = Vector3.Lerp(velocity, target, acceleration * Time.deltaTime);
            transform.position += velocity * Time.deltaTime;
        }
    }
}
