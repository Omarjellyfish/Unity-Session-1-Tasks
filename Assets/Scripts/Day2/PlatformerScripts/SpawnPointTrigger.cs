using UnityEngine;

public class SpawnPointTrigger : MonoBehaviour
{
    [SerializeField]
    private string spawnPointName = "spawn point";

    private void Reset()
    {
        // Ensure the collider exists and is set to trigger by default when added
        var col = GetComponent<Collider2D>();
        if (col != null)
            col.isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Prefer component lookup to avoid relying on names/tags; check for a Player component
        if (other.TryGetComponent<Player>(out var player))
        {
            player.SetSpawnPoint(transform.position);
            Debug.Log($"{spawnPointName} activated. Player spawn set to {transform.position}");
        }
        else if (other.CompareTag("Player"))
        {
            // Fallback: find transform and try to call SetSpawnPoint via GetComponent
            var p = other.GetComponent<Player>();
            if (p != null)
            {
                p.SetSpawnPoint(transform.position);
                Debug.Log($"{spawnPointName} activated via tag. Player spawn set to {transform.position}");
            }
        }
    }
}