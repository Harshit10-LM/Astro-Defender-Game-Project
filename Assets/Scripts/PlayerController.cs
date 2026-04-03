using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    public float boostSpeed = 10f;
    public float rotationSpeed = 600f;
    public float screenBoundaryX = 8f;
    public float screenBoundaryY = 4.5f;

    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.25f;

    // Private variables
    private Rigidbody2D rb;
    private float nextFireTime = 0f;
    private Camera mainCam;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mainCam = Camera.main;
    }

    void Update()
    {
        RotateTowardsMouse();
        HandleMovement();
        ClampPosition();
        HandleShooting();
    }

    void RotateTowardsMouse()
    {
        // Get mouse position in world space
        Vector3 mouseWorldPos = mainCam.ScreenToWorldPoint(Input.mousePosition);
        mouseWorldPos.z = 0f;

        // Direction from ship to mouse
        Vector3 direction = mouseWorldPos - transform.position;
        
        // Calculate the target angle (offset by 90° since ship sprite faces up)
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;

        // Smoothly rotate toward the target angle
        float currentAngle = transform.eulerAngles.z;
        float newAngle = Mathf.MoveTowardsAngle(currentAngle, targetAngle, rotationSpeed * Time.deltaTime);
        transform.rotation = Quaternion.Euler(0f, 0f, newAngle);
    }

    void HandleMovement()
    {
        // WASD / Arrow key input
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        float moveY = Input.GetAxisRaw("Vertical");   // W/S or Up/Down

        Vector2 moveDir = new Vector2(moveX, moveY).normalized;

        // Hold Left Shift to boost
        float currentSpeed = Input.GetKey(KeyCode.LeftShift) ? boostSpeed : moveSpeed;

        if (rb != null)
        {
            rb.linearVelocity = moveDir * currentSpeed;
        }
        else
        {
            transform.position += (Vector3)(moveDir * currentSpeed * Time.deltaTime);
        }
    }

    void ClampPosition()
    {
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -screenBoundaryX, screenBoundaryX);
        pos.y = Mathf.Clamp(pos.y, -screenBoundaryY, screenBoundaryY);
        transform.position = pos;
    }

    void HandleShooting()
    {
        // Shoot with Space key
        if (Input.GetKey(KeyCode.Space) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        // Fire bullet in the direction the ship is facing
        Instantiate(bulletPrefab, firePoint.position, transform.rotation);

        if (AudioManager.instance != null)
            AudioManager.instance.PlayShoot();
    }
}
