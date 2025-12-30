using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class DeadZoneTrigger : MonoBehaviour
{
    [Tooltip("Optional friendly name for debug logs")]
    [SerializeField] private string zoneName = "DeadZone";

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Player>(out var player))
        {
            Debug.Log($"{zoneName}: Player entered dead zone -> respawning");
            player.Respawn();
        }
    }
}