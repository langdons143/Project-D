// Sarah Hannah Langdon
// 2026-04-10
// Advanced Unity Programming
// https://www.youtube.com/watch?v=bRcMVkJS3XQ


using UnityEngine;

public class Damage : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public float damage = 10f;

    public bool destroyOnImpact = false;

    private bool hasHit;

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;
        Debug.Log("Obstacle touched: " + other.gameObject.name);

        PlayerHealth hitPlayer =
            other.GetComponentInParent<PlayerHealth>();

        if (hitPlayer != null)
        {
            hitPlayer.TakeDamage(damage);

            if (destroyOnImpact)
            {
                hasHit = true;
                Destroy(gameObject);
            }
        }
        else if (destroyOnImpact && !other.isTrigger)
        {
            hasHit = true;
            Destroy(gameObject);
        }
    }
    
}
