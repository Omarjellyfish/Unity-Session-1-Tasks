using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Spawn")]
    [Tooltip("Initial spawn GameObject")]
    [SerializeField]
    private GameObject SpawnPoint;

    [Tooltip("Y value below which the player will be respawned")]
    [SerializeField]
    private float deadZoneY = -10f;

    // Current spawn location used for respawning the player
    private Vector3 currentSpawn;

    [SerializeField]
    private GameObject player;

    private void Awake()
    {
        currentSpawn = SpawnPoint != null ? SpawnPoint.transform.position : transform.position;
    }

    public void SetSpawnPoint(Vector3 spawnPosition)
    {
        currentSpawn = spawnPosition;
        Debug.Log($"Player spawn updated to {currentSpawn}");
    }

    public void Respawn()
    {
        // optional: clear velocity if using Rigidbody2D
        var rb = GetComponent<Rigidbody2D>();
        if (rb != null)
            rb.linearVelocity = Vector2.zero;

        transform.position = currentSpawn;
        Debug.Log("Player respawned to " + currentSpawn);
    }

    private void Update()
    {
        // auto-respawn when below Y threshold
        if (transform.position.y < deadZoneY)
        {
            Respawn();
        }

        // Player movement / input handling goes here
    }
}