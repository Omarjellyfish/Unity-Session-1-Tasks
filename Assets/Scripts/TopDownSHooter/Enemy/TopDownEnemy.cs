using UnityEngine;

public class TopDownEnemy : Enemy
{
    [Header("References")]
    [SerializeField] private GameObject zombieSprite;

    [Header("Attack Settings")]
    [SerializeField] private float Cooldown = 1f;
    public static System.Action OnEnemyDeath;
    
    private Animator animator;
    private Rigidbody2D rb;
    private bool isMoving = false;
    private float lastAttackTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = zombieSprite.GetComponent<Animator>();
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if (isDead) return;

        // Try to find player if lost
        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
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
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        // Stop if in attack range
        if (distanceToPlayer <= attackRange)
        {
            rb.linearVelocity = Vector2.zero;
            isMoving = false;
            return;
        }

        // Move towards player
        Vector2 direction = (player.transform.position - transform.position).normalized;
        rb.linearVelocity = direction * moveSpeed;

        isMoving = true;
    }

    private void RotateTowardsPlayer()
    {
        if (zombieSprite == null || player == null) return;

        Vector2 direction = (player.transform.position - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        zombieSprite.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void UpdateAnimation()
    {
        animator.SetBool("isMoving", isMoving);
    }

    public override void Attack()
    {
        if (player == null)
        {
            Debug.LogWarning("Cannot attack: player is null");
            return;
        }

        Debug.Log("Zombie attacks for " + attackDamage + " damage!");

        if(TopDownPlayer.Instance == null)
        {
            Debug.LogWarning("Cannot attack: TopDownPlayer.Instance is null");
            return;
        }
        TopDownPlayer.Instance?.TakeDamage(attackDamage);  
    }

    protected override void Die()
    {
        base.Die();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;
        if (animator != null)
            animator.SetTrigger("Die");
        
        // Invoke death event for UI to update kill count
        OnEnemyDeath?.Invoke();
        
        Debug.Log("Enemy died!");
    }
}