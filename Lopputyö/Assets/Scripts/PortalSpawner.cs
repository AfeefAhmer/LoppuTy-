
using UnityEngine;

public class PortalSpawner : MonoBehaviour
{
    public GameObject portalPrefab;
    public Transform spawnPoint;

    private bool portalSpawned = false;

    private void Update()
    {
        if (!portalSpawned &&
            EnemySpawner.activeSpawners == 0)
        {
            Vector3 position = spawnPoint != null
                ? spawnPoint.position
                : transform.position;

            Instantiate(
                portalPrefab,
                position,
                Quaternion.identity
            );

            portalSpawned = true;
        }
    }
}
