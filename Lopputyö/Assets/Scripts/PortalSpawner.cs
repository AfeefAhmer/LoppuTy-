
using UnityEngine;
using TMPro;

public class PortalSpawner : MonoBehaviour
{
    public GameObject portalPrefab;
    public Transform spawnPoint;

    [Header("Win Text")]
    public TMP_Text winText;

    private bool portalSpawned = false;

    private void Start()
    {
        if (winText != null)
        {
            winText.text = "";
        }
    }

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

            ShowWinText();
        }
    }

    private void ShowWinText()
    {
        if (winText != null)
        {
            winText.text = "YOU WIN!\nFIND PORTAL TO GO BACK";

            // YELLOW
            winText.color = new Color(1f, 1f, 0f, 1f);
            winText.faceColor = Color.yellow;
        }
    }
}
