using UnityEngine;

public class TopDownPlayer : MonoBehaviour, IDamagable
{
    [SerializeField] private int health = 100;
    [SerializeField] private int maxHealth = 100;

    public static System.Action OnTakeDamage;
    public static System.Action OnPlayerHeal;
    public static TopDownPlayer Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
/*            Destroy(gameObject);
*/        }
    }

    private void Start()
    {
        if (health <= 0)
            health = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        if (gameObject == null || !gameObject.activeSelf)
            return;
        OnTakeDamage?.Invoke();
        Debug.Log("Player takes " + damage + " damage! Health: " + health);
        health -= damage;

        if (health <= 0)
        {
            Die();
        }
    }

    public void Die()
    {
        if (gameObject != null && gameObject.activeSelf)
        {
            gameObject.SetActive(false);
            Debug.Log("Player died!");
        }
    }

    public int GetHealth() => health;
    public int GetMaxHealth() => maxHealth;
    public void Heal(int amount) {
        Debug.Log("Player heals " + amount + " health! Health: " + health);
        health = Mathf.Min(health + amount, maxHealth);
        Debug.Log("Player health after healing: " + health);
        OnPlayerHeal?.Invoke();

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("HealthPickup"))
        {
            Heal(20);
            Destroy(collision.gameObject);
        }
    }
    private void Update()
    {
        
    }
}
