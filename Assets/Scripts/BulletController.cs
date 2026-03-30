using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Settings")]
    public float bulletSpeed = 15f;
    public GameObject explosionPrefab;

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = new Vector2(0f, bulletSpeed);
    }

    void Update()
    {
        if (transform.position.y > 8f)
        {
            Destroy(gameObject);
        }
    }

void OnTriggerEnter2D(Collider2D other)
{
if (other.CompareTag("Meteor"))
{
    if (explosionPrefab != null)
        Instantiate(explosionPrefab, other.transform.position, Quaternion.identity);

    // ADD THIS LINE 👇
    if (AudioManager.instance != null)
        AudioManager.instance.PlayExplosion();

    if (ScoreManager.instance != null)
        ScoreManager.instance.AddScore(ScoreManager.instance.scorePerMeteor);

    Destroy(other.gameObject);
    Destroy(gameObject);
}
}
}