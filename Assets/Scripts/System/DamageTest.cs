using UnityEngine;
using UnityEngine.InputSystem;

public class DamageTest : MonoBehaviour
{
    [Header("References")]
    public Health hp;

    [Header("Input Actions")]
    [SerializeField] private InputActionReference damageAction; // e.g. T
    [SerializeField] private InputActionReference healAction;   // e.g. Y

    private void OnEnable()
    {
        if (damageAction != null)
        {
            damageAction.action.Enable();
            damageAction.action.performed += OnDamage;
        }

        if (healAction != null)
        {
            healAction.action.Enable();
            healAction.action.performed += OnHeal;
        }
    }

    private void OnDisable()
    {
        if (damageAction != null)
            damageAction.action.performed -= OnDamage;

        if (healAction != null)
            healAction.action.performed -= OnHeal;
    }

    private void OnDamage(InputAction.CallbackContext ctx)
    {
        if (!hp) return;
        hp.TakeDamage(10f);
    }

    private void OnHeal(InputAction.CallbackContext ctx)
    {
        if (!hp) return;
        hp.Heal(10f);
    }
}
