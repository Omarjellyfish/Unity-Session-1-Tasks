using System.Collections;
using UnityEngine;

public class CarSpawner : MonoBehaviour
{
    [Header("Spawn")]
    [Tooltip("Car prefab must have a Rigidbody")]
    [SerializeField] private GameObject carPrefab;
    [Tooltip("One or more spawn points. If empty, spawns at this GameObject's position.")]
    [SerializeField] private Transform[] spawnPoints;

    [Header("Motion")]
    [Tooltip("Initial linear speed given to each spawned car (units/sec)")]
    [SerializeField] private float initialSpeed = 6f;
    [Tooltip("Normalized direction in local space of spawn point. Use (1,0,0) for right, (-1,0,0) for left.")]
    [SerializeField] private Vector3 localDirection = Vector3.right;
    [Tooltip("How quickly velocity decays toward zero (0 = no decay, larger = faster). Used as Lerp t per second.")]
    [SerializeField] private float decayRate = 1.5f;
    [Tooltip("When car velocity magnitude falls below this, it is considered stopped and will be respawned/destroyed.")]
    [SerializeField] private float stopThreshold = 0.2f;

    [Header("Respawn")]
    [Tooltip("Delay after a car stops before spawning the next one")]
    [SerializeField] private float respawnDelay = 0.5f;
    [Tooltip("If true, spawn points are used in round-robin; otherwise always use index 0 or this object position if none assigned")]
    [SerializeField] private bool cycleSpawnPoints = false;

    private Coroutine spawnLoopCoroutine;

    private void Start()
    {
        if (carPrefab == null)
        {
            Debug.LogError($"{nameof(CarSpawner)} needs a carPrefab assigned.", this);
            enabled = false;
            return;
        }

        spawnLoopCoroutine = StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        int nextSpawnIndex = 0;

        while (true)
        {
            Transform spawn = GetSpawnTransform(nextSpawnIndex);
            if (cycleSpawnPoints && spawnPoints != null && spawnPoints.Length > 0)
                nextSpawnIndex = (nextSpawnIndex + 1) % spawnPoints.Length;

            GameObject instance = Instantiate(carPrefab, spawn.position, spawn.rotation);
            Rigidbody rb = instance.GetComponent<Rigidbody>();
            if (rb == null)
            {
                Debug.LogWarning("Spawned car has no Rigidbody. Destroying and skipping spawn.", instance);
                Destroy(instance);
                yield return new WaitForSeconds(respawnDelay);
                continue;
            }

            // Compute world-space direction using spawn rotation
            Vector3 worldDir = spawn.TransformDirection(localDirection.normalized);
            rb.linearVelocity = worldDir * initialSpeed;

            // Wait while the car is alive and above stop threshold
            while (instance != null)
            {
                // Decay velocity toward zero
                rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, decayRate * Time.deltaTime);

                if (rb.linearVelocity.sqrMagnitude <= stopThreshold * stopThreshold)
                {
                    // Close to stopping: destroy and break to spawn another
                    Destroy(instance);
                    break;
                }

                yield return null;
            }

            // small delay before next spawn
            yield return new WaitForSeconds(respawnDelay);
        }
    }

    private Transform GetSpawnTransform(int index)
    {
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            if (index >= 0 && index < spawnPoints.Length)
                return spawnPoints[index];
            return spawnPoints[0];
        }

        // fallback: use this GameObject's transform
        return transform;
    }

    private void OnDisable()
    {
        if (spawnLoopCoroutine != null)
            StopCoroutine(spawnLoopCoroutine);
    }

    private void OnDrawGizmosSelected()
    {
        // visualize spawn directions in 3D
        if (spawnPoints != null && spawnPoints.Length > 0)
        {
            Gizmos.color = Color.green;
            foreach (var s in spawnPoints)
            {
                if (s == null) continue;
                Vector3 dir = s.TransformDirection(localDirection.normalized);
                Gizmos.DrawLine(s.position, s.position + dir);
            }
        }
        else
        {
            Gizmos.color = Color.green;
            Vector3 dir = transform.TransformDirection(localDirection.normalized);
            Gizmos.DrawLine(transform.position, transform.position + dir);
        }
    }
}