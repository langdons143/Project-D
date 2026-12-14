using UnityEngine;

public class LavaMoveUp : MonoBehaviour
{
    public float riseSpeed = 0.5f;
    public float startDelay = 3f;

    private float timer;

    private void Update()
    {
        // Wait before the lava begins rising
        timer += Time.deltaTime;

        if (timer >= startDelay)
        {
            // Moves the lava upward
            transform.position +=
                Vector3.up * riseSpeed * Time.deltaTime;
        }
    }
}