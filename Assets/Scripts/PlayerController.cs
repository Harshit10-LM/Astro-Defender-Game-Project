using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float screenBoundaryX = 8f;

    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.25f;

    // Private variables
    private Rigidbody2D rb;
    private float nextFireTime = 0f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        HandleMovement();
        ClampPosition();
        HandleShooting();
    }

    void HandleMovement()
    {
        float moveInput = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, 0f);
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -screenBoundaryX, screenBoundaryX);
        transform.position = pos;
    }

    void HandleShooting()
    {
        // Check if Space is held AND enough time has passed since last shot
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();

            // Set the next allowed fire time
            nextFireTime = Time.time + fireRate;
        }
    }

void Shoot()
{
    Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

    // ADD THIS LINE 👇
    if (AudioManager.instance != null)
        AudioManager.instance.PlayShoot();
}
}
