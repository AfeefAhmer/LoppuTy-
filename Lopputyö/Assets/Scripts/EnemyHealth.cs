using UnityEngine;

// Put this on your enemy (it needs a Collider too).
// Guns, bats and knives damage it through IDamageable, and it updates the health bar.
public class EnemyHealth : MonoBehaviour, IDamageable
{
    public float MaxHealth = 50f;
    public float CurrentHealth = 50f;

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

        if (CurrentHealth <= 0f)
        {
            Die();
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
        Debug.Log(name + " died!");
        Destroy(gameObject);
    }
}