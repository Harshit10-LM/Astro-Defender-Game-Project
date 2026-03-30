using UnityEngine;

public class MeteorController : MonoBehaviour
{
    [Header("Movement")]
    public float fallSpeed = 3f;
    public float rotationSpeed = 100f;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(0f, -fallSpeed);

        // Each meteor tumbles at a different speed!
        rotationSpeed = Random.Range(-150f, 150f);
    }

    void Update()
    {
        // Spin the meteor as it falls
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);

        if (transform.position.y < -8f)
        {
            if (HealthManager.instance != null)
                HealthManager.instance.TakeDamage(1);
            Destroy(gameObject);
        }
    }
}
