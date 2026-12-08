
using UnityEngine;

public class KeyPickup : MonoBehaviour
{
    public KeyCode pickupKey = KeyCode.E;
    public float pickupDistance = 3f;
    public Camera playerCamera;

    private PlayerHand hand;

    void Start()
    {
        hand = GetComponent<PlayerHand>();

        if (hand == null)
            hand = GetComponentInParent<PlayerHand>();

        if (playerCamera == null)
            playerCamera = Camera.main;
    }

    void Update()
    {
        if (Input.GetKeyDown(pickupKey))
        {
            TryPickupKey();
        }
    }

    void TryPickupKey()
    {
        if (hand == null || playerCamera == null)
            return;

        Ray ray = new Ray(
            playerCamera.transform.position,
            playerCamera.transform.forward
        );

        RaycastHit hit;

        if (Physics.Raycast(
            ray,
            out hit,
            pickupDistance,
            Physics.DefaultRaycastLayers,
            QueryTriggerInteraction.Ignore))
        {
            KeyItem key =
                hit.collider.GetComponentInParent<KeyItem>();

            if (key != null)
            {
                hand.AddItem(key);
                Debug.Log("Avain poimittu!");
                return;
            }

            Debug.Log("Tie avaimeen on estetty: " + hit.collider.name);
        }
    }
}
