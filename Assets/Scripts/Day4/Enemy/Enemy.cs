using UnityEngine;

public abstract class Enemy : MonoBehaviour,IEnemy
{
    [Header("Enemy Stats")]
    [SerializeField] protected float health = 100f;
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] protected float attackDamage = 10f;
    [SerializeField] protected float attackRange = 2f;

    protected Transform player;
    protected bool isDead = false;
    protected void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }
    public abstract void Move();
    public abstract void Attack();

    public virtual void TakeDamage(float damage) { 
        health -= damage;
        if (health <= 0 && !isDead) {
            Die();
        }
    }
    protected virtual void Die() {
        isDead= true;
        gameObject.SetActive(false);
    }


    protected bool IsPlayerInRange(float range)
    {
        if (player == null) return false;
        return Vector2.Distance(transform.position, player.position) <= range;
    }

}
