using UnityEngine;
using UnityEngine.SceneManagement;

// Put this on your enemy (it needs a Collider too).
// Guns, bats and knives damage it through IDamageable, and it updates the health bar.
public class EnemyHealth : MonoBehaviour, IDamageable
{
    public float MaxHealth = 50f;
    public float CurrentHealth = 50f;

    [Header("Hit Effects (optional)")]
    public GameObject hitVFX;               // plays every time the enemy is hit (blood, sparks...)
    public AudioClip hitSound;              // plays every time the enemy is hit
    public Vector3 effectOffset = new Vector3(0f, 1f, 0f);   // where the effect spawns, relative to the enemy
    public bool sprayAwayFromPlayer = true; // points the effect away from the camera

    [Header("Death Effects (optional)")]
    public GameObject deathVFX;             // plays once when the enemy dies
    public AudioClip deathSound;            // plays when the enemy dies (falls back to the hit sound)

    [Header("Effect Settings")]
    public float vfxLifetime = 3f;          // seconds before a spawned effect is cleaned up
    [Range(0f, 1f)] public float soundVolume = 1f;

    private EnemeyHealthBar healthBar;
    private bool isDead;

    private void Awake()
    {
        CurrentHealth = MaxHealth;
    }

    private void Start()
    {
        // Find the bar first, then show the starting health
        healthBar = GetComponentInChildren<EnemeyHealthBar>(true);
        UpdateHealthBar();
    }

    // Called by weapons (IDamageable)
    public void TakeDamage(float amount)
    {
        if (isDead) return;

        CurrentHealth -= amount;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0f, MaxHealth);

        UpdateHealthBar();

        Debug.Log(name + " took " + amount + " damage. Health: " + CurrentHealth);

        // Hit effects play on every hit, including the killing blow
        SpawnEffect(hitVFX);

        if (CurrentHealth <= 0f)
        {
            Die();
        }
        else
        {
            PlaySound(hitSound);
        }
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.SetHealth(Mathf.CeilToInt(CurrentHealth), Mathf.CeilToInt(MaxHealth));
        }
    }

    private void Die()
    {
        isDead = true;

        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(10);
        }

        Debug.Log(name + " died! +10 Score");

        SpawnEffect(deathVFX);
        PlaySound(deathSound != null ? deathSound : hitSound);

        Destroy(gameObject);
    }

    // ---------- Effects ----------

    private void SpawnEffect(GameObject prefab)
    {
        if (prefab == null) return;

        Vector3 position = transform.position + effectOffset;
        Quaternion rotation = Quaternion.identity;

        // Face the effect away from the player so blood sprays the right way
        if (sprayAwayFromPlayer && Camera.main != null)
        {
            Vector3 away = position - Camera.main.transform.position;
            if (away.sqrMagnitude > 0.001f) rotation = Quaternion.LookRotation(away);
        }

        // Spawned on its own (not a child), so it keeps playing after the enemy is destroyed
        GameObject fx = Instantiate(prefab, position, rotation);
        Destroy(fx, vfxLifetime);
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null) return;

        // Plays at a point in the world, so it isn't cut off when the enemy is destroyed
        AudioSource.PlayClipAtPoint(clip, transform.position + effectOffset, soundVolume);
    }
}