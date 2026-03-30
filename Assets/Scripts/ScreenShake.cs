using UnityEngine;
using System.Collections;

public class ScreenShake : MonoBehaviour
{
    // Global reference so any script can trigger a shake
    public static ScreenShake instance;

    private Vector3 originalPosition;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // Remember the camera's starting position
        originalPosition = transform.position;
    }

    // -----------------------------------------------
    // Call this to shake the screen!
    // duration = how long it shakes
    // magnitude = how violent the shake is
    // -----------------------------------------------
    public void Shake(float duration, float magnitude)
    {
        StartCoroutine(ShakeCoroutine(duration, magnitude));
    }

    IEnumerator ShakeCoroutine(float duration, float magnitude)
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            // Pick a random position near the original
            float x = originalPosition.x + Random.Range(-1f, 1f) * magnitude;
            float y = originalPosition.y + Random.Range(-1f, 1f) * magnitude;

            // Move the camera to that random position
            transform.position = new Vector3(x, y, originalPosition.z);

            elapsed += Time.deltaTime;

            // Wait one frame then do it again
            yield return null;
        }

        // Snap back to original position when done
        transform.position = originalPosition;
    }
}
