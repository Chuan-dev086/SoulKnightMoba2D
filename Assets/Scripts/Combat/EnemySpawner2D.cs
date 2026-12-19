using UnityEngine;

/// <summary>
/// Periodically spawns enemy chasers around the arena edges while the player is alive.
/// </summary>
public class EnemySpawner2D : MonoBehaviour
{
    [SerializeField] private EnemyDummy2D enemyPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private int maxEnemies = 10;
    [SerializeField] private float spawnHalfWidth = 9f;
    [SerializeField] private float spawnHalfHeight = 5f;

    private PlayerHealth2D playerHealth;
    private float spawnTimer;
    private int activeEnemies;

    private void Awake()
    {
        spawnTimer = spawnInterval;
    }

    private void Start()
    {
        playerHealth = FindFirstObjectByType<PlayerHealth2D>();
    }

    private void OnEnable()
    {
        EnemyDummy2D.OnAnyEnemyDefeated += HandleEnemyDefeated;
    }

    private void OnDisable()
    {
        EnemyDummy2D.OnAnyEnemyDefeated -= HandleEnemyDefeated;
    }

    private void Update()
    {
        if (enemyPrefab == null || (playerHealth != null && playerHealth.IsDead))
        {
            return;
        }

        if (activeEnemies >= maxEnemies)
        {
            return;
        }

        spawnTimer = Mathf.Max(0f, spawnTimer - Time.deltaTime);
        if (spawnTimer > 0f)
        {
            return;
        }

        SpawnAtEdge();
        spawnTimer = spawnInterval;
    }

    private void SpawnAtEdge()
    {
        Vector2 pos = Random.Range(0, 4) switch
        {
            0 => new Vector2(-spawnHalfWidth, Random.Range(-spawnHalfHeight, spawnHalfHeight)),
            1 => new Vector2(spawnHalfWidth, Random.Range(-spawnHalfHeight, spawnHalfHeight)),
            2 => new Vector2(Random.Range(-spawnHalfWidth, spawnHalfWidth), -spawnHalfHeight),
            _ => new Vector2(Random.Range(-spawnHalfWidth, spawnHalfWidth), spawnHalfHeight),
        };

        Instantiate(enemyPrefab, pos, Quaternion.identity);
        activeEnemies++;
    }

    private void HandleEnemyDefeated()
    {
        activeEnemies = Mathf.Max(0, activeEnemies - 1);
    }
}
