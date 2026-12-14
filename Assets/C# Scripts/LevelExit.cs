
using UnityEngine;

public class LevelExit : MonoBehaviour
{
    private bool activated;

    private void OnTriggerEnter(Collider other)
    {
        if (activated) return;

        PlayerHealth player =
            other.GetComponentInParent<PlayerHealth>();

        if (player != null &&
            RandomLevelManager.instance != null)
        {
            activated = true;

            // Rewards the player for completing the level
            if (ScoreManager.sManager != null)
            {
                ScoreManager.sManager.IncreaseScore(100);
            }

            RandomLevelManager.instance.LoadRandomLevel();
        }
    }
}
