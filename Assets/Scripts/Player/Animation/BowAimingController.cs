using UnityEngine;
using UnityEngine.InputSystem;

public class BowAimingController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private Transform cameraTransform;

    [Header("Input Action")]
    [SerializeField] private InputActionReference aimAction; // RMB / LT

    [Header("Weapon Settings")]
    [Tooltip("Must match your WeaponType enum: Bow = 1")]
    [SerializeField] private int bowWeaponTypeValue = 1;

    [Header("Aim Limits")]
    [Tooltip("Up/down aiming range (degrees)")]
    public float maxAimPitch = 60f;

    [Tooltip("Left/right aiming range (degrees)")]
    public float maxAimYaw = 40f;

    private static readonly int HashWeaponType = Animator.StringToHash("WeaponType");
    private static readonly int HashIsAiming   = Animator.StringToHash("isAiming");
    private static readonly int HashAimX       = Animator.StringToHash("aimX");
    private static readonly int HashAimY       = Animator.StringToHash("aimY");

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
        playerTransform = transform;
        cameraTransform = Camera.main != null ? Camera.main.transform : null;
    }

    private void OnEnable()
    {
        if (aimAction != null)
            aimAction.action.Enable();
    }

    private void Update()
    {
        if (!animator || !playerTransform || !cameraTransform) return;

        // Only allow aiming when bow is equipped
        int weaponType = animator.GetInteger(HashWeaponType);
        bool bowEquipped = (weaponType == bowWeaponTypeValue);

        if (!bowEquipped)
        {
            animator.SetBool(HashIsAiming, false);
            animator.SetFloat(HashAimX, 0f);
            animator.SetFloat(HashAimY, 0f);
            return;
        }

        bool aimHeld = (aimAction != null) && (aimAction.action.ReadValue<float>() > 0.5f);

        animator.SetBool(HashIsAiming, aimHeld);

        if (!aimHeld)
        {
            animator.SetFloat(HashAimX, 0f);
            animator.SetFloat(HashAimY, 0f);
            return;
        }

        // Camera forward in player local space
        Vector3 localForward = playerTransform.InverseTransformDirection(cameraTransform.forward);

        float yaw = Mathf.Atan2(localForward.x, localForward.z) * Mathf.Rad2Deg;
        float pitch = -Mathf.Asin(Mathf.Clamp(localForward.y, -1f, 1f)) * Mathf.Rad2Deg;

        yaw = Mathf.Clamp(yaw, -maxAimYaw, maxAimYaw);
        pitch = Mathf.Clamp(pitch, -maxAimPitch, maxAimPitch);

        float aimX = (maxAimYaw <= 0.001f) ? 0f : yaw / maxAimYaw;       // -1..1
        float aimY = (maxAimPitch <= 0.001f) ? 0f : pitch / maxAimPitch; // -1..1

        animator.SetFloat(HashAimX, aimX);
        animator.SetFloat(HashAimY, aimY);
    }
}
