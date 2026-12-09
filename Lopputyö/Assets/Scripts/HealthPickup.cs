using UnityEngine;

// Put this on any object (medkit, potion...) that should heal the player.
// By default you just walk close to it. No clicking, and no collider setup needed.
public class HealthPickup : MonoBehaviour
{
    [Header("Healing")]
    public int healAmount = 25;
    public bool onlyIfHurt = true;          // don't use it up when health is already full

    [Header("How to Pick Up")]
    public float pickupRadius = 1.5f;       // walk this close and it's picked up automatically
    public bool requirePressE = false;      // on = you must look at it and press E instead
    public KeyCode pickupKey = KeyCode.E;
    public float pickupDistance = 3f;       // press-E mode: how far away you can grab it
    public float aimRadius = 0.15f;         // press-E mode: makes aiming forgiving

    [Header("Effects (optional)")]
    public GameObject pickupVFX;
    public AudioClip pickupSound;
    [Range(0f, 1f)] public float soundVolume = 1f;
    public float vfxLifetime = 3f;

    [Header("Idle Animation")]
    public bool spin = true;
    public float spinSpeed = 90f;           // degrees per second
    public bool bob = true;
    public float bobHeight = 0.15f;
    public float bobSpeed = 2f;

    Vector3 startPos;
    PlayerHealth player;
    bool collected;

    void Start()
    {
        startPos = transform.position;
        player = GetPlayer();
    }

    void Update()
    {
        if (collected) return;

        Animate();

        if (requirePressE)
        {
            if (Input.GetKeyDown(pickupKey) && IsLookedAt()) TryCollect(player);
        }
        else
        {
            CheckWalkOver();
        }
    }

    void Animate()
    {
        if (spin) transform.Rotate(0f, spinSpeed * Time.deltaTime, 0f, Space.World);

        if (bob)
        {
            transform.position = startPos + Vector3.up * (Mathf.Sin(Time.time * bobSpeed) * bobHeight);
        }
    }

    // Walk-over mode: just checks how close the player is
    void CheckWalkOver()
    {
        if (player == null)
        {
            player = GetPlayer();
            if (player == null) return;
        }

        float distance = Vector3.Distance(player.transform.position, transform.position);
        if (distance <= pickupRadius) TryCollect(player);
    }

    void TryCollect(PlayerHealth target)
    {
        if (target == null || collected) return;

        if (onlyIfHurt && target.CurrentHealth >= target.MaxHealth)
        {
            return; // already full, leave it for later
        }

        collected = true;
        target.Heal(healAmount);

        if (pickupVFX != null)
        {
            GameObject fx = Instantiate(pickupVFX, transform.position, Quaternion.identity);
            Destroy(fx, vfxLifetime);
        }

        if (pickupSound != null)
        {
            AudioSource.PlayClipAtPoint(pickupSound, transform.position, soundVolume);
        }

        Destroy(gameObject);
    }

    // Press-E mode: is the middle of the screen on this object?
    bool IsLookedAt()
    {
        Camera cam = Camera.main;
        if (cam == null) return false;

        Ray ray = cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));

        if (!Physics.SphereCast(ray, aimRadius, out RaycastHit hit, pickupDistance, ~0, QueryTriggerInteraction.Collide))
            return false;

        return hit.collider.GetComponentInParent<HealthPickup>() == this;
    }

    PlayerHealth GetPlayer()
    {
        // The camera is normally a child of the player
        if (Camera.main != null)
        {
            PlayerHealth p = Camera.main.GetComponentInParent<PlayerHealth>();
            if (p != null) return p;
        }

        return FindObjectOfType<PlayerHealth>();
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, pickupRadius);
    }
}