
using UnityEngine;

public class FloorDamage : MonoBehaviour
{
    public float damage = 10f;
    public float damageCooldown = 1f;

    private float nextDamageTime;

    // Damages the player while standing on the floor
    private void OnCollisionStay(Collision collision)
    {
        PlayerHealth player =
            collision.gameObject.GetComponentInParent<PlayerHealth>();

        if (player != null && Time.time >= nextDamageTime)
        {
            player.TakeDamage(damage);

            nextDamageTime = Time.time + damageCooldown;

            Debug.Log("Floor damaged player: " + player.health);
        }
    }
}
