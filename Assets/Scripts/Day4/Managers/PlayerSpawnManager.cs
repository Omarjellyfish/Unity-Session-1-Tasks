using UnityEngine;

public class PlayerSpawnManager : MonoBehaviour
{
    [Header("Player Settings")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnPoint;

    [Header("Death Settings")]
    [SerializeField] private float deadZoneY = -10f;
    [SerializeField] private float respawnDelay = 1f;

    private GameObject spawnedPlayer;
    private Rigidbody2D playerRb;
    private Player playerScript;
    private bool isRespawning = false;

    void Awake()
    {
        SpawnPlayer();
    }

    void Update()
    {
        // Check if player fell off the map
        if (playerRb != null && playerRb.transform.position.y < deadZoneY && !isRespawning)
        {
            HandleFallDeath();
        }
    }

    private void SpawnPlayer()
    {
        if (playerPrefab != null && spawnPoint != null)
        {
            spawnedPlayer = Instantiate(playerPrefab, spawnPoint.position, Quaternion.identity);
            playerRb = spawnedPlayer.GetComponent<Rigidbody2D>();
            playerScript = spawnedPlayer.GetComponent<Player>();

            if (playerRb == null)
            {
                Debug.LogError("Player prefab is missing Rigidbody2D component!");
            }

            if (playerScript == null)
            {
                Debug.LogError("Player prefab is missing Player script component!");
            }
        }
        else
        {
            Debug.LogError("Player prefab or spawn point is not assigned!");
        }
    }

    private void HandleFallDeath()
    {
        if (playerScript != null && !playerScript.IsDead())
        {
            Debug.Log("Player fell into dead zone!");
            playerScript.TriggerDeath();
        }
    }

    public void RespawnPlayer()
    {
        if (isRespawning) return;

        isRespawning = true;

        if (playerRb != null)
        {
            // Reset velocity and position
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
            playerRb.transform.position = spawnPoint.position;
            playerRb.transform.rotation = Quaternion.identity;

            // Reset player state
            if (playerScript != null)
            {
                playerScript.Respawn(spawnPoint.position);
            }
        }
        else
        {
            // Player was destroyed, spawn a new one
            SpawnPlayer();
        }

        Invoke(nameof(ResetRespawnFlag), respawnDelay);
    }

    private void ResetRespawnFlag()
    {
        isRespawning = false;
    }

    // Public getters
    public GameObject GetSpawnedPlayer() => spawnedPlayer;
    public Vector3 GetSpawnPosition() => spawnPoint != null ? spawnPoint.position : Vector3.zero;
}