
using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    public static int activeSpawners = 0;

    [Header("Enemy")]
    public GameObject enemyPrefab;

    [Header("Spawn Settings")]
    public float spawnInterval = 2f;
    public int enemiesPerWave = 3;
    public int maxTotalEnemies = 20;
    public float spawnRadius = 10f;

    private int totalSpawned = 0;
    private bool registered = false;

    private void OnEnable()
    {
        activeSpawners++;
        registered = true;
    }

    private void OnDisable()
    {
        if (registered)
        {
            activeSpawners--;
            registered = false;
        }
    }

    private IEnumerator Start()
    {
        while (totalSpawned < maxTotalEnemies)
        {
            int enemiesThisWave = Mathf.Min(
                enemiesPerWave,
                maxTotalEnemies - totalSpawned
            );

            GameObject[] waveEnemies =
                new GameObject[enemiesThisWave];

            // Spawn wave
            for (int i = 0; i < enemiesThisWave; i++)
            {
                if (enemyPrefab == null)
                {
                    Debug.LogWarning("Enemy Prefab is missing!");
                    yield break;
                }

                Vector2 randomPosition =
                    Random.insideUnitCircle * spawnRadius;

                Vector3 spawnPosition = transform.position +
                    new Vector3(randomPosition.x, 0, randomPosition.y);

                waveEnemies[i] = Instantiate(
                    enemyPrefab,
                    spawnPosition,
                    Quaternion.identity
                );

                totalSpawned++;
            }

            Debug.Log("Wave spawned!");

            // Wait until all enemies in this wave are destroyed
            while (true)
            {
                bool enemiesAlive = false;

                foreach (GameObject enemy in waveEnemies)
                {
                    if (enemy != null)
                    {
                        enemiesAlive = true;
                        break;
                    }
                }

                if (!enemiesAlive)
                    break;

                yield return null;
            }

            Debug.Log("Wave completed!");

            yield return new WaitForSeconds(spawnInterval);
        }

        Debug.Log("All waves completed!");

        Destroy(gameObject);
    }
}
