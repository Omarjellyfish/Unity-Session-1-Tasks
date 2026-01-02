using UnityEngine;

public class Chest : MonoBehaviour
{
    [SerializeField] private Animator animator;
    
    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
        
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance == null)
        {
            Debug.LogWarning("GameManager.Instance is null when chest triggered.");
            return;
        }

        if (GameManager.Instance.GetCoinCount() == 0)
        {
            Debug.Log("WIN");
            animator?.SetTrigger("Win");
            Debug.Log("WIN");
            
        }
        else
        {
            Debug.Log($"Chest triggered but {GameManager.Instance.GetCoinCount()} coins remain.");
        }
    }
}