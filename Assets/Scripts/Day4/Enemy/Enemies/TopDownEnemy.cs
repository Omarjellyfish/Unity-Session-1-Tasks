using UnityEngine;

public class TopDownEnemy : Enemy
{
    [Header("References")]
    [SerializeField] private GameObject zombieSprite;

    [Header("Attack Settings")]
    [SerializeField] private float Cooldown = 1f;

    private Animator animator;
    private Rigidbody2D rb;
    private bool isMoving = false;
    private float lastAttackTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = zombieSprite.GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    void Update()
    {
        if (isDead) return;

        // Try to find player if lost
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player")?.transform;
            return;
        }

        UpdateAnimation();
        RotateTowardsPlayer();
    }

    void FixedUpdate()
    {
        if (isDead || player == null) return;

        Move();

        // Attack if in range and cooldown is ready
        if (IsPlayerInRange(attackRange) && Time.time >= lastAttackTime + Cooldown)
        {
            Attack();
            lastAttackTime = Time.time;
        }
    }

    public override void Move()
    {
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Stop if in attack range
        if (distanceToPlayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            isMoving = false;
            return;
        }

        // Move towards player
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        isMoving = true;
    }

    private void RotateTowardsPlayer()
    {
        if (zombieSprite == null || player == null) return;

        Vector2 direction = (player.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        zombieSprite.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void UpdateAnimation()
    {
        animator.SetBool("isMoving", isMoving);
    }

    public override void Attack()
    {
        Debug.Log("Zombie attacks for " + attackDamage + " damage!");

        // Try to damage player
        IDamagable damagable = player.GetComponent<IDamagable>();
        if (damagable != null)
        {
            damagable.TakeDamage(attackDamage);
        }

        // Trigger attack animation
        animator.SetTrigger("Attack");
    }

    protected override void Die()
    {
        base.Die();
        rb.linearVelocity = Vector2.zero;
        animator.SetTrigger("Die");
        // Optionally: Destroy(gameObject, 2f);
    }
}