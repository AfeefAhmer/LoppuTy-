
using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy")]
    public GameObject enemyPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 5f;
    public int enemiesPerWave = 3;
    public int maxTotalEnemies = 20;
    public float spawnRadius = 10f;

    private int totalSpawned = 0;

    private void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    private IEnumerator SpawnEnemies()
    {
        while (totalSpawned < maxTotalEnemies)
        {
            for (int i = 0; i < enemiesPerWave; i++)
            {
                if (totalSpawned >= maxTotalEnemies)
                    break;

                SpawnEnemy();
            }

            if (totalSpawned >= maxTotalEnemies)
                break;

            yield return new WaitForSeconds(spawnInterval);
        }

        Destroy(gameObject);
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("Enemy Prefab is missing!");
            return;
        }

        Vector2 randomPosition =
            Random.insideUnitCircle * spawnRadius;

        Vector3 spawnPosition = transform.position +
            new Vector3(randomPosition.x, 0, randomPosition.y);

        Instantiate(
            enemyPrefab,
            spawnPosition,
            Quaternion.identity
        );

        totalSpawned++;
    }
}
