using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [Header("UI Reference")]
    public TextMeshProUGUI scoreText;

    [Header("Score Settings")]
    public int scorePerMeteor = 10;
    public float comboWindow = 2f;

    // Current score and combo
    private int currentScore = 0;
    private int comboCount = 0;
    private float comboTimer = 0f;

    // Global reference
    public static ScoreManager instance;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        currentScore = 0;
        UpdateScoreUI();
    }

    void Update()
    {
        // Count down the combo timer every frame
        if (comboTimer > 0f)
        {
            comboTimer -= Time.deltaTime;

            // If timer runs out, reset combo
            if (comboTimer <= 0f)
            {
                comboCount = 0;
            }
        }
    }

    public void AddScore(int amount)
    {
        // Increase combo count
        comboCount++;

        // Reset the combo timer
        comboTimer = comboWindow;

        // Calculate bonus — more combo = more points!
        int comboBonus = comboCount > 1 ? (comboCount - 1) * 5 : 0;
        int totalPoints = amount + comboBonus;

        currentScore += totalPoints;
        UpdateScoreUI();

        StartCoroutine(ScorePop());

        // Log combo to console so you can see it working
        if (comboCount > 1)
        {
            Debug.Log("COMBO x" + comboCount + "! +" + totalPoints + " points!");
        }
    }

void UpdateScoreUI()
{
    if (scoreText != null)
        scoreText.text = "SCORE: " + currentScore;
}

    System.Collections.IEnumerator ScorePop()
    {
        scoreText.transform.localScale = new Vector3(1.3f, 1.3f, 1f);
        yield return new WaitForSeconds(0.1f);
        scoreText.transform.localScale = new Vector3(1f, 1f, 1f);
    }

    public int GetScore()
    {
        return currentScore;
    }
}
