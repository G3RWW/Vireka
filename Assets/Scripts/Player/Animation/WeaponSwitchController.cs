using UnityEngine;
using UnityEngine.InputSystem;

public enum WeaponType
{
    Bow = 1,
    Katana = 2
}

public class WeaponSwitchController : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private InputActionReference equipWeaponAction; // Q

    public WeaponType currentWeapon = WeaponType.Bow;

    private static readonly int WeaponTypeHash     = Animator.StringToHash("WeaponType");
    private static readonly int NextWeaponTypeHash = Animator.StringToHash("NextWeaponType");
    private static readonly int SwitchWeaponHash   = Animator.StringToHash("SwitchWeapon");

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void OnEnable()
    {
        equipWeaponAction.action.Enable();
        equipWeaponAction.action.performed += OnSwitch;
    }

    private void OnDisable()
    {
        equipWeaponAction.action.performed -= OnSwitch;
    }

    private void Start()
    {
        SetWeapon(currentWeapon);
    }

    private void OnSwitch(InputAction.CallbackContext ctx)
    {
        currentWeapon = (currentWeapon == WeaponType.Bow) ? WeaponType.Katana : WeaponType.Bow;
        SetWeapon(currentWeapon);
        animator.SetTrigger(SwitchWeaponHash);
    }

    private void SetWeapon(WeaponType weapon)
    {
        animator.SetInteger(WeaponTypeHash, (int)weapon);
        animator.SetInteger(NextWeaponTypeHash, (int)weapon);
    }
}
