using UnityEngine;
using UnityEngine.InputSystem;

public class DashController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference moveAction; // Vector2 (WASD)
    [SerializeField] private InputActionReference dashAction; // Button (Shift / Space)

    [Header("Dash Settings")]
    [Tooltip("If player is not moving, dash forward by default.")]
    public bool defaultForwardIfNoInput = true;

    [Tooltip("Lock direction when dash starts.")]
    public bool lockDirectionOnDash = true;

    [Tooltip("Optional: block dash spam.")]
    public float dashCooldown = 0.35f;

    private float cooldownTimer;

    // Animator hashes
    private static readonly int HashDash  = Animator.StringToHash("Dash");
    private static readonly int HashDashX = Animator.StringToHash("dashX");
    private static readonly int HashDashY = Animator.StringToHash("dashY");

    private Vector2 lastMoveDir = Vector2.up; // default forward

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
        if (dashAction != null)
        {
            dashAction.action.Enable();
            dashAction.action.performed += OnDashPerformed;
        }
    }

    private void OnDisable()
    {
        if (dashAction != null)
            dashAction.action.performed -= OnDashPerformed;
    }

    private void Update()
    {
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        // Track last input direction (for dash direction)
        Vector2 move = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        if (move.sqrMagnitude > 0.01f)
        {
            // Normalize to prevent diagonal being stronger
            lastMoveDir = move.normalized;
        }
    }

    private void OnDashPerformed(InputAction.CallbackContext ctx)
    {
        if (!animator) return;
        if (cooldownTimer > 0f) return;

        Vector2 dir = GetDashDirection();

        animator.SetFloat(HashDashX, dir.x);
        animator.SetFloat(HashDashY, dir.y);
        animator.SetTrigger(HashDash);

        cooldownTimer = dashCooldown;
    }

    private Vector2 GetDashDirection()
    {
        Vector2 move = moveAction != null ? moveAction.action.ReadValue<Vector2>() : Vector2.zero;

        if (!lockDirectionOnDash)
        {
            // If not locking, use current input
            if (move.sqrMagnitude > 0.01f)
                return SnapTo4Directions(move);

            return defaultForwardIfNoInput ? Vector2.up : Vector2.zero;
        }

        // Lock direction: use last known direction if no input
        if (move.sqrMagnitude > 0.01f)
            return SnapTo4Directions(move);

        return defaultForwardIfNoInput ? SnapTo4Directions(lastMoveDir) : Vector2.zero;
    }

    private Vector2 SnapTo4Directions(Vector2 input)
    {
        input = input.normalized;

        // Choose the dominant axis (4-way only)
        if (Mathf.Abs(input.x) > Mathf.Abs(input.y))
            return new Vector2(Mathf.Sign(input.x), 0f);

        return new Vector2(0f, Mathf.Sign(input.y));
    }
}
