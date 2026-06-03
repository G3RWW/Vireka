using UnityEngine;

public class KatanaHitboxDamage : MonoBehaviour
{
    public float damage = 25f;
    public LayerMask enemyLayer;

    [Header("Refs")]
    public PlayerKatanaAttackSimple katanaController;

    private void Reset()
    {
        Collider c = GetComponent<Collider>();
        if (c) c.isTrigger = true;
    }

    private void Awake()
    {
        if (!katanaController)
            katanaController = GetComponentInParent<PlayerKatanaAttackSimple>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!katanaController) return;
        if (!katanaController.damageEnabled) return; // << MAIN FIX

        if (((1 << other.gameObject.layer) & enemyLayer) == 0)
            return;

        EnemyHealth hp = other.GetComponentInParent<EnemyHealth>();
        if (!hp) return;

        hp.TakeDamage(damage);
    }
}
