
using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public float healAmount = 25f;

    // Detects when the player touches the health pickup
    private void OnTriggerEnter(Collider other)
    {
        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        // Only collect if the player needs health
        if (player != null && player.health < player.maxHealth)
        {
            player.Heal(healAmount);

            // Play pickup sound
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX(
                    AudioManager.instance.Pickup);
            }

            // Remove the health pickup
            Destroy(gameObject);
        }
    }
}
