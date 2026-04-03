using UnityEngine;

public class BulletController : MonoBehaviour
{
    [Header("Laser Settings")]
    public float bulletSpeed = 25f;
    public GameObject explosionPrefab;

    [Header("Laser Trail")]
    public float trailLength = 1.5f;
    public float laserWidth = 0.15f;
    public Color laserColor = new Color(0f, 1f, 1f, 1f); // Cyan laser

    private Rigidbody2D rb;
    private LineRenderer laserTrail;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        // Move in the direction the bullet is facing (inherits ship rotation)
        rb.linearVelocity = transform.up * bulletSpeed;

        // Create a laser trail effect via LineRenderer
        laserTrail = gameObject.GetComponent<LineRenderer>();
        if (laserTrail == null)
            laserTrail = gameObject.AddComponent<LineRenderer>();

        laserTrail.positionCount = 2;
        laserTrail.startWidth = laserWidth;
        laserTrail.endWidth = laserWidth * 0.3f;
        laserTrail.material = new Material(Shader.Find("Sprites/Default"));

        // Gradient: bright at front, fades at tail
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[] {
                new GradientColorKey(laserColor, 0f),
                new GradientColorKey(laserColor, 1f)
            },
            new GradientAlphaKey[] {
                new GradientAlphaKey(1f, 0f),
                new GradientAlphaKey(0f, 1f)
            }
        );
        laserTrail.colorGradient = gradient;
        laserTrail.sortingOrder = 5;
    }

    void Update()
    {
        // Update laser trail positions
        if (laserTrail != null)
        {
            laserTrail.SetPosition(0, transform.position);
            laserTrail.SetPosition(1, transform.position - transform.up * trailLength);
        }

        // Destroy if laser goes off screen in any direction
        if (Mathf.Abs(transform.position.x) > 12f || Mathf.Abs(transform.position.y) > 10f)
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

            if (AudioManager.instance != null)
                AudioManager.instance.PlayExplosion();

            if (ScoreManager.instance != null)
                ScoreManager.instance.AddScore(ScoreManager.instance.scorePerMeteor);

            Destroy(other.gameObject);
            Destroy(gameObject);
        }
    }
}