using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using Unity.IO.LowLevel.Unsafe;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Player Settings")]
    [SerializeField] private int maxLives = 100;
    [SerializeField] private float respawnDelay = 2f;

    private PlayerSpawnManager spawnManager;
    private int currentLives;

    // coin tracking
    private int coinCount;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
        
        Application.targetFrameRate = 60;

    }

    private void OnEnable()
    {
        Player.OnPlayerDeath += HandlePlayerDeath;
        Player.OnPlayerRespawn += HandlePlayerRespawn;
    }

    private void OnDisable()
    {
        Player.OnPlayerDeath -= HandlePlayerDeath;
        Player.OnPlayerRespawn -= HandlePlayerRespawn;
    }

    private void Start()
    {
        currentLives = maxLives;
        spawnManager = FindFirstObjectByType<PlayerSpawnManager>();

        coinCount = GameObject.FindGameObjectsWithTag("Collectable").Length;

        if (spawnManager == null)
        {
            Debug.LogError("PlayerSpawnManager not found in scene!");
        }
    }

    private void HandlePlayerDeath()
    {
        currentLives--;

        Debug.Log($"Lives remaining: {currentLives}");

        if (currentLives > 0)
        {
            StartCoroutine(RespawnPlayerAfterDelay());
        }
        else
        {
            StartCoroutine(GameOver());
        }
    }

    private void HandlePlayerRespawn()
    {
        Debug.Log("Player has respawned!");
    }

    private IEnumerator RespawnPlayerAfterDelay()
    {
        yield return new WaitForSeconds(respawnDelay);

        if (spawnManager != null)
        {
            spawnManager.RespawnPlayer();
        }
    }

    private IEnumerator GameOver()
    {
        Debug.Log("Game Over!");

        yield return new WaitForSeconds(3f);

        RestartGame();
    }

    public void RestartGame()
    {
        currentLives = maxLives;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void AddLife()
    {
        currentLives++;
    }

    public int GetCurrentLives() => currentLives;
    public int GetMaxLives() => maxLives;

    // coin API
    public void CollectCoin()
    {
        coinCount = Mathf.Max(0, coinCount - 1);
        Debug.Log($"Collected coin. Remaining: {coinCount}");
    }

    public int GetCoinCount() => coinCount;
}