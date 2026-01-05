using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KillCountDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI killCountText;    private int killCount = 0;
    [SerializeField] private TextMeshProUGUI HealthText;
    int health;
    private void Start()
    {
        if (killCountText == null)
        {
            Debug.LogError("KillCountDisplay: No UI element assigned!");
            return;
        }
        if(HealthText == null)
        {
            Debug.LogError("KillCountDisplay: No Health UI element assigned!");
            return;
        }
        health= TopDownPlayer.Instance.GetHealth();

        // Subscribe to enemy death event
        TopDownEnemy.OnEnemyDeath += OnEnemyKilled;
        TopDownPlayer.OnTakeDamage += OnDamageTaken;
        TopDownPlayer.OnPlayerHeal += OnHeal;

        // Initialize display
        UpdateKillCountDisplay();
        UpdateHealthDisplay();
    }

    private void OnEnemyKilled()
    {
        killCount++;
        UpdateKillCountDisplay();
        Debug.Log("Enemies killed: " + killCount);
    }

    private void OnHeal()
    {
        health = TopDownPlayer.Instance.GetHealth();
        UpdateHealthDisplay();
        Debug.Log("Player health: " + health);

    }
    private void OnDamageTaken()
    {
        health = TopDownPlayer.Instance.GetHealth();

        UpdateHealthDisplay();
        Debug.Log("Player health: " + health);
    }

    private void UpdateHealthDisplay()
    {
        if (HealthText != null)
        {
            HealthText.text = "Health: " + health.ToString();
        }
    }   
    private void UpdateKillCountDisplay()
    {
        if (killCountText != null)
        {
            killCountText.text= killCount.ToString();
        }

        if (killCountText != null)
        {
            killCountText.text = "Kills: " + killCount.ToString();
        }
    }

    private void OnDestroy()
    {
        TopDownEnemy.OnEnemyDeath -= OnEnemyKilled;
    }
}