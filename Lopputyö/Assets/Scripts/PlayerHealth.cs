
using UnityEngine;
using System;
using TMPro;

public class PlayerHealth : MonoBehaviour
{
    public int MaxHealth = 100;
    public int CurrentHealth = 100;

    [Header("Game Over")]
    public TMP_Text gameOverText;

    [Header("Player Controls")]
    public MonoBehaviour[] scriptsToDisable;

    public event Action OnHealthChange;

    private bool isDead = false;

    private void Awake()
    {
        CurrentHealth = MaxHealth;

        if (gameOverText != null)
        {
            gameOverText.text = "";
        }
    }

    private void Start()
    {
        OnHealthChange?.Invoke();
    }

    public void TakeDamage(int damage)
    {
        if (isDead)
            return;

        CurrentHealth -= damage;
        CurrentHealth = Mathf.Max(0, CurrentHealth);

        OnHealthChange?.Invoke();

        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    public void Heal(int amount)
    {
        if (isDead)
            return;

        CurrentHealth += amount;
        CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);

        OnHealthChange?.Invoke();
    }

    private void Die()
    {
        if (isDead)
            return;

        isDead = true;

        Debug.Log("Player died!");

        if (gameOverText != null)
        {
            gameOverText.text = "GAME OVER";
            gameOverText.color = Color.red;
        }

        // Disable all player scripts
        MonoBehaviour[] allScripts = GetComponentsInChildren<MonoBehaviour>();

        foreach (MonoBehaviour script in allScripts)
        {
            if (script != this)
            {
                script.enabled = false;
            }
        }
    }
}
