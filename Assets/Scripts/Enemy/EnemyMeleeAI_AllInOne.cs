using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class EnemyMeleeAI_Simple : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Ranges")]
    public float chaseRange = 12f;
    public float attackRange = 0.25f; // REAL melee range (after subtracting capsule radiuses)

    [Header("Movement")]
    public float moveSpeed = 2.5f;
    public float turnSpeed = 10f;

    [Header("Attack")]
    public float attackCooldown = 1.2f;
    public float damage = 10f;

    [Header("Animator Params")]
    public Animator animator;
    public string isMovingBool = "isMoving";
    public string attackTrigger = "Attack";

    [Header("Weapon Hitboxes (Trigger Colliders on weapon bones)")]
    public Collider weaponHitboxL;
    public Collider weaponHitboxR;

    [Header("Player Filter")]
    public LayerMask playerLayer;

    private CharacterController cc;
    private CharacterController targetCC;

    private float cooldownTimer;

    private bool damageEnabled;
    private bool alreadyHitThisSwing;

    private int HashIsMoving;
    private int HashAttack;

    private void Reset()
    {
        animator = GetComponentInChildren<Animator>();
    }

    private void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (!animator) animator = GetComponentInChildren<Animator>();

        HashIsMoving = Animator.StringToHash(isMovingBool);
        HashAttack = Animator.StringToHash(attackTrigger);

        // Make sure hitboxes are triggers (but keep them enabled always, we control with damageEnabled)
        if (weaponHitboxL) weaponHitboxL.isTrigger = true;
        if (weaponHitboxR) weaponHitboxR.isTrigger = true;
    }

    private void Start()
    {
        if (!target)
        {
            GameObject p = GameObject.FindGameObjectWithTag("Player");
            if (p) target = p.transform;
        }

        if (target)
            targetCC = target.GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (!target) return;

        // cooldown tick
        if (cooldownTimer > 0f)
            cooldownTimer -= Time.deltaTime;

        // distance check (CORRECT for melee)
        float meleeDist = GetMeleeDistanceToTarget();

        // too far -> idle
        if (meleeDist > chaseRange)
        {
            SetMoving(false);
            return;
        }

        // rotate to face target
        FaceTarget();

        // chase until in attack range
        if (meleeDist > attackRange)
        {
            SetMoving(true);

            Vector3 dir = (targetCC ? targetCC.bounds.center : target.position) - cc.bounds.center;
            dir.y = 0f;

            if (dir.sqrMagnitude > 0.0001f)
            {
                Vector3 move = dir.normalized * moveSpeed;
                cc.Move(move * Time.deltaTime);
            }

            return;
        }

        // in range -> stop + attack
        SetMoving(false);

        if (cooldownTimer <= 0f)
        {
            animator.SetTrigger(HashAttack);
            cooldownTimer = attackCooldown;
        }
    }

    private void SetMoving(bool moving)
    {
        if (animator)
            animator.SetBool(HashIsMoving, moving);
    }

    private void FaceTarget()
    {
        Vector3 lookPos = targetCC ? targetCC.bounds.center : target.position;

        Vector3 dir = lookPos - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.0001f)
            return;

        Quaternion lookRot = Quaternion.LookRotation(dir.normalized);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            lookRot,
            1f - Mathf.Exp(-turnSpeed * Time.deltaTime)
        );
    }

    // This fixes your “stands next to him but never attacks” issue
    private float GetMeleeDistanceToTarget()
    {
        Vector3 myCenter = cc.bounds.center;
        Vector3 targetCenter = targetCC ? targetCC.bounds.center : target.position;

        float centerDist = Vector3.Distance(myCenter, targetCenter);

        float myRadius = cc.radius;
        float targetRadius = targetCC ? targetCC.radius : 0.5f;

        // distance between capsule surfaces
        return centerDist - (myRadius + targetRadius);
    }

    // ==========================
    // Animation Events (put these in Attack clip)
    // ==========================

    public void EnableDamage()
    {
        damageEnabled = true;
        alreadyHitThisSwing = false;
    }

    public void DisableDamage()
    {
        damageEnabled = false;
    }

    // ==========================
    // Hit detection
    // ==========================

    private void OnTriggerEnter(Collider other)
    {
        if (!damageEnabled) return;
        if (alreadyHitThisSwing) return;

        // must be player layer
        if (((1 << other.gameObject.layer) & playerLayer) == 0)
            return;

        // must be the player's CharacterController collider
        if (other.GetComponent<CharacterController>() == null)
            return;

        Health hp = other.GetComponent<Health>();
        if (!hp) return;

        hp.TakeDamage(damage);

        alreadyHitThisSwing = true;
        damageEnabled = false; // HARD STOP so staying inside collider won't spam
    }
}
