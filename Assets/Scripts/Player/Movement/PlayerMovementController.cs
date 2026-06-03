using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovementAndDashController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Animator animator;

    [Header("Speeds")]
    public float walkSpeed = 3.0f;
    public float sprintSpeed = 6.0f;
    public float acceleration = 20f;

    [Header("Rotation")]
    public float turnSpeed = 12f;

    [Header("Gravity")]
    public float gravity = -18f;

    [Header("New Input System")]
    [SerializeField] private InputActionReference moveAction;    // Value/Vector2
    [SerializeField] private InputActionReference sprintAction;  // Button
    [SerializeField] private InputActionReference dashAction;    // Button

    [Header("Dash Settings")]
    public float dashSpeed = 10f;
    public float dashDuration = 0.20f;
    public float dashCooldown = 0.35f;

    [Tooltip("If player is not moving, dash forward by default.")]
    public bool defaultForwardIfNoInput = true;

    [Tooltip("Lock direction when dash starts.")]
    public bool lockDirectionOnDash = true;

    [Tooltip("During dash, ignore normal movement input.")]
    public bool lockMovementDuringDash = true;

    private float dashCooldownTimer;

    private CharacterController cc;

    private Vector3 verticalVelocity;
    private Vector3 currentMove;

    private Vector2 lastMoveDir = Vector2.up;

    // Dash runtime
    private bool isDashing;
    private float dashTimer;
    private Vector3 dashWorldDir;

    // Animator hashes (MUST match your parameter names EXACTLY)
    private static readonly int AnimSpeed       = Animator.StringToHash("Speed");
    private static readonly int AnimIsMoving    = Animator.StringToHash("IsMoving");
    private static readonly int AnimIsSprinting = Animator.StringToHash("IsSprinting");

    private static readonly int AnimDash  = Animator.StringToHash("Dash");
    private static readonly int AnimDashX = Animator.StringToHash("dashX");
    private static readonly int AnimDashY = Animator.StringToHash("dashY");

    private void Awake()
    {
        cc = GetComponent<CharacterController>();

        if (!cameraTransform && Camera.main)
            cameraTransform = Camera.main.transform;
    }

    private void Reset()
    {
        cc = GetComponent<CharacterController>();
        animator = GetComponentInChildren<Animator>();
        cameraTransform = Camera.main != null ? Camera.main.transform : null;
    }

    private void OnEnable()
    {
        if (moveAction) moveAction.action.Enable();
        if (sprintAction) sprintAction.action.Enable();

        if (dashAction)
        {
            dashAction.action.Enable();
            dashAction.action.performed += OnDashPerformed;
        }
    }

    private void OnDisable()
    {
        if (moveAction) moveAction.action.Disable();
        if (sprintAction) sprintAction.action.Disable();

        if (dashAction)
        {
            dashAction.action.performed -= OnDashPerformed;
            dashAction.action.Disable();
        }
    }

    private void Update()
    {
        if (!cameraTransform) return;

        if (dashCooldownTimer > 0f)
            dashCooldownTimer -= Time.deltaTime;

        // --- DASH MOVEMENT (takes priority) ---
        if (isDashing)
        {
            dashTimer += Time.deltaTime;

            // keep gravity
            ApplyGravity();

            Vector3 dashMove = dashWorldDir * dashSpeed;
            Vector3 finalMove = dashMove + Vector3.up * verticalVelocity.y;

            cc.Move(finalMove * Time.deltaTime);

            if (dashTimer >= dashDuration)
            {
                isDashing = false;
                dashTimer = 0f;
            }

            // animator update (optional)
            if (animator)
            {
                animator.SetBool(AnimIsMoving, true);
                animator.SetBool(AnimIsSprinting, false);
                animator.SetFloat(AnimSpeed, dashSpeed);
            }

            return; // skip normal movement
        }

        // --- INPUT ---
        Vector2 input = moveAction ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;
        input = Vector2.ClampMagnitude(input, 1f);

        bool isMoving = input.sqrMagnitude > 0.0001f;
        bool isSprinting = isMoving && sprintAction != null && sprintAction.action.IsPressed();

        // Track last direction (for dash direction)
        if (input.sqrMagnitude > 0.01f)
            lastMoveDir = input.normalized;

        float targetSpeed = isSprinting ? sprintSpeed : walkSpeed;

        // --- CAMERA RELATIVE MOVE ---
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        Vector3 desiredDir = (camRight * input.x + camForward * input.y);
        Vector3 desiredVel = desiredDir * (targetSpeed * input.magnitude);

        // Smooth movement
        currentMove = Vector3.MoveTowards(currentMove, desiredVel, acceleration * Time.deltaTime);

        // Rotate towards movement
        if (currentMove.sqrMagnitude > 0.001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(currentMove.normalized, Vector3.up);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRot,
                1f - Mathf.Exp(-turnSpeed * Time.deltaTime)
            );
        }

        // --- GRAVITY ---
        ApplyGravity();

        // --- MOVE ---
        Vector3 finalMoveNormal = currentMove + Vector3.up * verticalVelocity.y;
        cc.Move(finalMoveNormal * Time.deltaTime);

        // --- ANIMATOR ---
        if (animator)
        {
            animator.SetBool(AnimIsMoving, isMoving);
            animator.SetBool(AnimIsSprinting, isSprinting);
            animator.SetFloat(AnimSpeed, currentMove.magnitude);
        }
    }

    private void ApplyGravity()
    {
        if (cc.isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        verticalVelocity.y += gravity * Time.deltaTime;
    }

    private void OnDashPerformed(InputAction.CallbackContext ctx)
    {
        if (!animator) return;
        if (dashCooldownTimer > 0f) return;
        if (isDashing) return;

        Vector2 dashDir2D = GetDashDirection();

        // Convert dash direction to world space (camera relative)
        Vector3 camForward = cameraTransform.forward;
        Vector3 camRight = cameraTransform.right;
        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        dashWorldDir = (camRight * dashDir2D.x + camForward * dashDir2D.y).normalized;

        // Start dash
        isDashing = true;
        dashTimer = 0f;

        // Animator
        animator.SetFloat(AnimDashX, dashDir2D.x);
        animator.SetFloat(AnimDashY, dashDir2D.y);
        animator.SetTrigger(AnimDash);

        dashCooldownTimer = dashCooldown;
    }

    private Vector2 GetDashDirection()
    {
        Vector2 move = moveAction ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        if (!lockDirectionOnDash)
        {
            if (move.sqrMagnitude > 0.01f)
                return SnapTo4Directions(move);

            return defaultForwardIfNoInput ? Vector2.up : Vector2.zero;
        }

        if (move.sqrMagnitude > 0.01f)
            return SnapTo4Directions(move);

        return defaultForwardIfNoInput ? SnapTo4Directions(lastMoveDir) : Vector2.zero;
    }

    private Vector2 SnapTo4Directions(Vector2 input)
    {
        input = input.normalized;

        // 4-way snap: choose dominant axis
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            return new Vector2(Mathf.Sign(input.x), 0f);

        return new Vector2(0f, Mathf.Sign(input.y));
    }
}
