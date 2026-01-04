using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class KillCountDisplay : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI killCountText;    private int killCount = 0;

    private void Start()
    {
        if (killCountText == null)
        {
            Debug.LogError("KillCountDisplay: No UI element assigned!");
            return;
        }

        // Subscribe to enemy death event
        TopDownEnemy.OnEnemyDeath += OnEnemyKilled;

        // Initialize display
        UpdateKillCountDisplay();
    }

    private void OnEnemyKilled()
    {
        killCount++;
        UpdateKillCountDisplay();
        Debug.Log("Enemies killed: " + killCount);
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