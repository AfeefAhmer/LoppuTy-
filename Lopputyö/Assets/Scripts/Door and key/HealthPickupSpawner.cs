using System.Collections;
using UnityEngine;

// Spawns a health pickup now and then, in an area around a chosen object.
// Only one pickup exists at a time: the next one waits until the last is collected.
public class HealthPickupSpawner : MonoBehaviour
{
    [Header("What to Spawn")]
    public GameObject pickupPrefab;          // your medkit prefab (with HealthPickup on it)

    [Header("Where")]
    public Transform center;                 // spawns around this object (empty = this spawner)
    public float minRadius = 3f;             // not too close to the center
    public float maxRadius = 15f;            // not too far from the center
    public LayerMask groundMask = ~0;        // what counts as ground
    public float rayStartHeight = 3f;        // how far above the center the ground check starts (lower this for low ceilings)
    public float rayLength = 20f;
    public float heightOffset = 0.5f;        // how far above the ground the pickup floats
    public float clearRadius = 0.4f;         // needs this much free space (so it won't spawn inside walls)
    [Range(0f, 1f)] public float minGroundFlatness = 0.7f;   // skips steep slopes (1 = only flat ground)
    public int maxAttempts = 15;             // tries to find a good spot before giving up this round

    [Header("When")]
    public float minInterval = 20f;          // shortest wait before a spawn
    public float maxInterval = 60f;          // longest wait before a spawn
    [Range(0f, 1f)] public float spawnChance = 0.7f;   // chance it actually spawns each time (so it's only "sometimes")
    public float despawnAfter = 0f;          // 0 = stays until picked up

    GameObject current;

    Transform Center { get { return center != null ? center : transform; } }

    void Start()
    {
        if (pickupPrefab == null)
        {
            Debug.LogError("HealthPickupSpawner: no Pickup Prefab assigned.", this);
            return;
        }

        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            // One at a time: wait until the last pickup is collected or gone
            while (current != null) yield return null;

            yield return new WaitForSeconds(Random.Range(minInterval, maxInterval));

            // Only sometimes
            if (Random.value > spawnChance) continue;

            TrySpawn();
        }
    }

    // Right-click the component header and choose "Spawn Now" to test it
    [ContextMenu("Spawn Now")]
    void SpawnNow()
    {
        if (current == null) TrySpawn();
    }

    void TrySpawn()
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            if (!FindSpot(out Vector3 position)) continue;

            current = Instantiate(pickupPrefab, position, Quaternion.identity);
            if (despawnAfter > 0f) Destroy(current, despawnAfter);
            return;
        }

        Debug.Log("HealthPickupSpawner: couldn't find a free spot this time.");
    }

    bool FindSpot(out Vector3 position)
    {
        position = Vector3.zero;

        // Random point in the ring, spread evenly across its area
        float angle = Random.value * Mathf.PI * 2f;
        float dist = Mathf.Sqrt(Random.Range(minRadius * minRadius, maxRadius * maxRadius));
        Vector3 flat = new Vector3(Mathf.Cos(angle) * dist, 0f, Mathf.Sin(angle) * dist);

        // Find the ground below that point
        Vector3 origin = Center.position + flat + Vector3.up * rayStartHeight;
        if (!Physics.Raycast(origin, Vector3.down, out RaycastHit hit, rayLength, groundMask, QueryTriggerInteraction.Ignore))
            return false;

        if (hit.normal.y < minGroundFlatness) return false;

        Vector3 spot = hit.point + Vector3.up * heightOffset;

        // Make sure nothing is in the way
        if (Physics.CheckSphere(spot, clearRadius, ~0, QueryTriggerInteraction.Ignore)) return false;

        position = spot;
        return true;
    }

    // Shows the spawn area in the Scene view when selected
    void OnDrawGizmosSelected()
    {
        Transform c = Center;

        Gizmos.color = Color.green;
        DrawCircle(c.position, maxRadius);
        Gizmos.color = Color.yellow;
        DrawCircle(c.position, minRadius);
    }

    static void DrawCircle(Vector3 centerPos, float radius)
    {
        const int steps = 48;
        Vector3 prev = centerPos + new Vector3(radius, 0f, 0f);

        for (int i = 1; i <= steps; i++)
        {
            float a = (i / (float)steps) * Mathf.PI * 2f;
            Vector3 next = centerPos + new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
            Gizmos.DrawLine(prev, next);
            prev = next;
        }
    }
}
