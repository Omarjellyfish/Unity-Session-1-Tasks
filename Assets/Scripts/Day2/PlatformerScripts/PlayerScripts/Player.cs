using UnityEngine;
using System.Collections;
using Unity.VectorGraphics;
using System.Linq;

public class Player : MonoBehaviour
{
    [Header("Player Stats")]
    [SerializeField] private float invincibilityTime = 2f;
    [SerializeField] private int PlayerHealth = 100;
    private Rigidbody2D rb;
    private Animator animator;
    private bool isDead = false;
    private bool isInvincible = false;

    // Events
    public static event System.Action OnPlayerDeath;
    public static event System.Action OnPlayerRespawn;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            
            if (!isDead && !isInvincible)
            {
                TriggerDeath();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.gameObject.CompareTag("Collectable"))
        {
            other.gameObject.SetActive(false);
            if (GameManager.Instance != null)
            {
                GameManager.Instance.CollectCoin();
                Debug.Log($"CoinCount After {GameManager.Instance.GetCoinCount()}");
            }
            else
            {
                Debug.LogWarning("GameManager.Instance is null - coin not tracked.");
            }
        }
        //set can win to true with event;
    }

    public void TriggerDeath()
    {
        if (isDead) return;

        isDead = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;
            animator.SetBool("Death", true);

        }

        OnPlayerDeath?.Invoke();

        Debug.Log("Player died!");
    }

    public void Respawn(Vector3 respawnPosition)
    {
        isDead = false;
        transform.position = respawnPosition;
        transform.rotation = Quaternion.identity;
        animator.SetBool("Death", false);

        if (rb != null)
        {
            rb.simulated = true;
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }

        StartCoroutine(InvincibilityCoroutine());

        OnPlayerRespawn?.Invoke();

        Debug.Log("Player respawned!");
    }

    private IEnumerator InvincibilityCoroutine()
    {
        isInvincible = true;

        SpriteRenderer sprite = GetComponent<SpriteRenderer>();
        if (sprite != null)
        {
            float blinkTime = 0.1f;
            float elapsed = 0f;

            while (elapsed < invincibilityTime)
            {
                sprite.enabled = !sprite.enabled;
                yield return new WaitForSeconds(blinkTime);
                elapsed += blinkTime;
            }

            sprite.enabled = true;
        }
        else
        {
            yield return new WaitForSeconds(invincibilityTime);
        }

        isInvincible = false;
    }

    public bool IsDead() => isDead;
    public bool IsInvincible() => isInvincible;
}