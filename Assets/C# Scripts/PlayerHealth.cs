// Sarah Hannah Langdon
// 2026-04-10
// Advanced Unity Programming
// https://www.youtube.com/watch?v=bRcMVkJS3XQ


using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    [Header("Respawn Settings")]
    public Transform respawnPoint;
    public int deathPenalty = 50;
    public float health;
    public float maxHealth = 100f;
    public Image healthBar;

    private bool isDead;

    private void Start()
    {
        health = maxHealth;
        UpdateHealthBar();
    }

    // Damages the player
    public void TakeDamage(float damage)
    {
        if (isDead) return;

        health = Mathf.Clamp(health - damage, 0, maxHealth);

        Debug.Log("Player Health: " + health);

        UpdateHealthBar();

        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.damage);
        }

        if (health <= 0)
        {
            Die();
        }
    }

    // Updates the health bar
    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            healthBar.fillAmount = health / maxHealth;
        }
    }

    // Restarts the level when the player dies
    private void Die()
    {
        if (isDead) return;

        isDead = true;

        // Deducts points from the player's score
        if (ScoreManager.sManager != null)
        {
            ScoreManager.sManager.IncreaseScore(-deathPenalty);
        }

        // Plays the death sound
        if (AudioManager.instance != null)
        {
            AudioManager.instance.PlaySFX(
                AudioManager.instance.onDeath);
        }

        Respawn();
    }

    private void Respawn()
    {
        if (respawnPoint == null)
        {
            Debug.LogError("No respawn point assigned!");
            return;
        }

        // Stops the player's current momentum
        Rigidbody rb = GetComponentInParent<Rigidbody>();

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            // Teleports the player back to the start
            rb.position = respawnPoint.position;
        }
        else
        {
            transform.position = respawnPoint.position;
        }

        // Restores the player's health
        health = maxHealth;
        UpdateHealthBar();

        isDead = false;

        Debug.Log("Player respawned!");
    }
    
    public void Heal(float amount)
    {
        if (isDead) return;

        health = Mathf.Clamp(health + amount, 0, maxHealth);

        UpdateHealthBar();

    }
}
