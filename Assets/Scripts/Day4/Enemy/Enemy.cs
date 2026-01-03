using UnityEngine;

public abstract class Enemy : MonoBehaviour,IEnemy,IDamagable
{
    [Header("Enemy Stats")]
    [SerializeField] protected int health = 20;
    [SerializeField] protected float moveSpeed = 3f;
    [SerializeField] protected int attackDamage = 10;
    [SerializeField] protected float attackRange = 2f;

    protected GameObject? player;
    protected bool isDead = false;
    protected void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }
    public abstract void Move();
    public abstract void Attack();

    public virtual void TakeDamage(int damage) { 
        health -= damage;
        Debug.Log(damage);
        Debug.Log(health);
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
        return Vector2.Distance(transform.position, player.transform.position) <= range;
    }

}
