using UnityEngine;
using TMPro;

public class HealthManager : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 5;
    private int currentHealth;

    [Header("UI References")]
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI livesText;

    // Makes this accessible from other scripts easily
    public static HealthManager instance;

    void Awake()
    {
        // Store a reference to this script
        // so other scripts can find it easily
        instance = this;
    }

    void Start()
    {
        // Set health to full at the start
        currentHealth = maxHealth;
        UpdateHealthUI();
    }

    // -----------------------------------------------
    // Call this to damage the player
    // -----------------------------------------------
public void TakeDamage(int amount)
{
    currentHealth -= amount;
    currentHealth = Mathf.Max(currentHealth, 0);
    UpdateHealthUI();

    // Play damage sound 👇
    if (AudioManager.instance != null)
        AudioManager.instance.PlayDamage();

    // Flash screen red
    StartCoroutine(FlashScreen());

    // Shake screen
    ScreenShake.instance.Shake(0.3f, 0.2f);

    if (currentHealth <= 0)
    {
        GameOver();
    }
}
    // -----------------------------------------------
    // Updates the UI text to show current health
    // -----------------------------------------------
void UpdateHealthUI()
{
    if (healthText != null)
        healthText.text = "HEALTH: " + currentHealth;

    if (livesText != null)
    {
        string hearts = "";
        for (int i = 0; i < currentHealth; i++)
            hearts += "♥ ";
        livesText.text = hearts;
    }
}

    // -----------------------------------------------
    // Briefly flashes the screen red on damage
    // -----------------------------------------------
    System.Collections.IEnumerator FlashScreen()
    {
        // Get the camera and flash its background red
        Camera.main.backgroundColor = new Color(0.5f, 0f, 0f);

        // Wait a tiny moment
        yield return new WaitForSeconds(0.1f);

        // Return to original dark space colour
        Camera.main.backgroundColor = new Color(0.02f, 0.02f, 0.08f);
    }

    // -----------------------------------------------
    // Called when health hits zero
    // -----------------------------------------------
void GameOver()
{
    Debug.Log("GAME OVER!");

    // Freeze the game
    Time.timeScale = 0f;

    // Show the game over screen!
    if (GameOverManager.instance != null)
        GameOverManager.instance.ShowGameOver();
}
}