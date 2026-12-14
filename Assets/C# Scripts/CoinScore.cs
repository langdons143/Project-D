// Sarah Hannah Langdon
// 2026-04-10
// Advanced Unity Programming
// https://www.youtube.com/watch?v=ES2jPGnWQoU


using UnityEngine;

public class CoinScore : MonoBehaviour
{
    public int coinValue = 10;

    private bool collected;

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player != null && ScoreManager.sManager != null)
        {
            collected = true;

            // Gives the player points
            ScoreManager.sManager.IncreaseScore(coinValue);

            // Plays the pickup sound
            if (AudioManager.instance != null)
            {
                AudioManager.instance.PlaySFX(
                    AudioManager.instance.Pickup);
            }

            // Removes the coin
            Destroy(gameObject);
        }
    }

    // Kept for compatibility with the old MazeGenerator
    public static void ResetCoins()
    {
    }
}
