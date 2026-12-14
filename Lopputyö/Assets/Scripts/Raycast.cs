
using UnityEngine;
using TMPro;

public class Raycast : MonoBehaviour
{
    [Header("Raycast")]
    [SerializeField] private float raylenght = 5f;

    private Camera _camera;

    [Header("Crosshair")]
    [SerializeField] private TMP_Text crosshair;

    [Header("Note")]
    [SerializeField] private KeyCode InteractKey = KeyCode.T;

    [Header("Door")]
    [SerializeField] private float doorRange = 3f;

    [Header("Pickup")]
    [SerializeField] private float pickupRange = 2f;

    private NoteController currentNote;

    private void Start()
    {
        _camera = Camera.main;
    }

    private void Update()
    {
        if (_camera == null)
        {
            _camera = Camera.main;
            return;
        }

        if (crosshair == null)
            return;

        if (currentNote != null && currentNote.IsOpen)
        {
            crosshair.text = "";
            return;
        }

        currentNote = null;

        Ray ray = _camera.ViewportPointToRay(
            new Vector3(0.5f, 0.5f, 0f)
        );

        if (Physics.Raycast(ray, out RaycastHit hit, raylenght))
        {
            // 1. NOTE - T
            NoteController note =
                hit.collider.GetComponentInParent<NoteController>();

            if (note != null)
            {
                currentNote = note;

                crosshair.text = "T";
                crosshair.color = Color.white;
                crosshair.faceColor = Color.white;

                if (Input.GetKeyDown(InteractKey))
                {
                    currentNote.ShowNote();
                }

                return;
            }

            // 2. PICKUP - E
            Item item =
                hit.collider.GetComponentInParent<Item>();

            if (item != null && hit.distance <= pickupRange)
            {
                crosshair.text = "E";
                crosshair.color = Color.white;
                crosshair.faceColor = Color.white;

                return;
            }

            // 3. DOOR / DRAWER - R
            DoorController door =
                hit.collider.GetComponentInParent<DoorController>();

            MoveObjectController moveObject =
                hit.collider.GetComponentInParent<MoveObjectController>();

            MoveableObject moveable =
                hit.collider.GetComponentInParent<MoveableObject>();

            if (hit.distance <= doorRange &&
                (door != null ||
                (moveObject != null && moveable != null)))
            {
                crosshair.text = "R";
                crosshair.color = Color.white;
                crosshair.faceColor = Color.white;

                return;
            }
        }

        // 4. NORMAL CROSSHAIR - +
        crosshair.text = "+";
        crosshair.color = Color.black;
        crosshair.faceColor = Color.black;
    }
}
