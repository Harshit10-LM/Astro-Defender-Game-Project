using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameOverManager : MonoBehaviour
{
    [Header("Game Over Panel")]
    public GameObject gameOverPanel;
    public TextMeshProUGUI finalScoreText;

    [Header("Quit Panel")]
    public GameObject quitPanel;
    public TextMeshProUGUI quitScoreText;

    // Global reference
    public static GameOverManager instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // Hide both panels at start
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        if (quitPanel != null)
            quitPanel.SetActive(false);
    }

    // -----------------------------------------------
    // Shows Game Over screen when health hits zero
    // -----------------------------------------------
    public void ShowGameOver()
    {
        StartCoroutine(ShowGameOverScreen());
    }

    System.Collections.IEnumerator ShowGameOverScreen()
    {
        // Half second dramatic pause
        yield return new WaitForSecondsRealtime(0.5f);

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Show final score on game over screen
        if (finalScoreText != null && ScoreManager.instance != null)
            finalScoreText.text = "Score: " + ScoreManager.instance.GetScore();
    }

    // -----------------------------------------------
    // Restart the game completely
    // -----------------------------------------------
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // -----------------------------------------------
    // Shows the Quit screen instead of quitting
    // -----------------------------------------------
    public void QuitGame()
    {
        // Hide the game over panel
        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Show the quit panel
        if (quitPanel != null)
            quitPanel.SetActive(true);
        

        // Show score on quit screen too
        if (quitScoreText != null && ScoreManager.instance != null)
            quitScoreText.text = "Your Score: " + ScoreManager.instance.GetScore();
    }
}

