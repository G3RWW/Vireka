using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public float maxHP = 100f;
    public float currentHP = 100f;

    [Header("Animator")]
    public Animator animator;
    public string hitTriggerName = "Hit";
    public string deathTriggerName = "Death";
    public string attackTriggerName = "Attack";

    [Header("Death Cleanup")]
    public float destroyDelay = 2.0f;

    private bool isDead;

    private int HashHit;
    private int HashDeath;
    private int HashAttack;

    private EnemyMeleeAI_Simple ai;
    private CharacterController cc;

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void Awake()
    {
        if (!animator) animator = GetComponentInChildren<Animator>();

        ai = GetComponent<EnemyMeleeAI_Simple>();
        cc = GetComponent<CharacterController>();

        HashHit = Animator.StringToHash(hitTriggerName);
        HashDeath = Animator.StringToHash(deathTriggerName);
        HashAttack = Animator.StringToHash(attackTriggerName);

        if (currentHP <= 0f) currentHP = maxHP;
        currentHP = Mathf.Clamp(currentHP, 0f, maxHP);
    }

    public void TakeDamage(float amount)
    {
        if (isDead) return;

        currentHP -= amount;
        currentHP = Mathf.Clamp(currentHP, 0f, maxHP);

        // Play hit animation
        if (animator)
        {
            animator.ResetTrigger(HashAttack);
            animator.SetTrigger(HashHit);
        }

        if (currentHP <= 0f)
            Die();
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        // Stop enemy logic
        if (ai) ai.enabled = false;
        if (cc) cc.enabled = false;

        if (animator)
            animator.SetTrigger(HashDeath);

        Destroy(gameObject, destroyDelay);
    }

    public bool IsDead() => isDead;
}
