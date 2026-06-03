using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerKatanaAttackSimple : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Animator animator;
    [SerializeField] private InputActionReference attackAction;

    [Header("State (read-only)")]
    public bool damageEnabled;

    private static readonly int HashAttack = Animator.StringToHash("Attack");

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void Awake()
    {
        if (!animator) animator = GetComponentInChildren<Animator>();
        damageEnabled = false;
    }

    private void OnEnable()
    {
        if (attackAction != null)
        {
            attackAction.action.Enable();
            attackAction.action.performed += OnAttack;
        }
    }

    private void OnDisable()
    {
        if (attackAction != null)
        {
            attackAction.action.performed -= OnAttack;
            attackAction.action.Disable();
        }
    }

    private void OnAttack(InputAction.CallbackContext ctx)
    {
        if (!animator) return;
        animator.SetTrigger(HashAttack);
    }

    // Animation Event (call inside Attack clip)
    public void EnableDamage()
    {
        damageEnabled = true;
    }

    // Animation Event (call inside Attack clip)
    public void DisableDamage()
    {
        damageEnabled = false;
    }
}
