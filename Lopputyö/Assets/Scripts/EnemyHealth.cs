
using UnityEngine;
using System;

public class EnemyHealth : MonoBehaviour
{
    public int MaxHealth = 50;
    public int CurrentHealth = 50;

    private EnemeyHealthBar healthBar;

    private void Awake()
    {
        CurrentHealth = MaxHealth;

        
    }

    private void Start()
    {
        UpdateHealthBar();
        healthBar = GetComponentInChildren<EnemeyHealthBar>(true);
    }

    public void TakeDamage(int damage)
    {
        CurrentHealth -= damage;
        CurrentHealth = Mathf.Clamp(CurrentHealth, 0, MaxHealth);

        UpdateHealthBar();

        Debug.Log("Enemy HP: " + CurrentHealth);

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.SetHealth(CurrentHealth, MaxHealth);
        }
    }

    private void Die()
    {
        Debug.Log("Enemy died!");
        Destroy(gameObject);
    }
}
