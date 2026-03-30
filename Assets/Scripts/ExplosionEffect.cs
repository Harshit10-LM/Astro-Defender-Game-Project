using UnityEngine;

public class ExplosionEffect : MonoBehaviour
{
    // How long the flash stays on screen
    public float lifetime = 0.15f;

    // How fast it grows outward
    public float growSpeed = 8f;

    void Update()
    {
        // Grow the explosion outward every frame
        transform.localScale += Vector3.one * growSpeed * Time.deltaTime;

        // Count down the lifetime
        lifetime -= Time.deltaTime;

        // When time is up, destroy it
        if (lifetime <= 0f)
        {
            Destroy(gameObject);
        }
    }
}