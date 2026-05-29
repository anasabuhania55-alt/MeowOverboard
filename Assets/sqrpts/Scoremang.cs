using UnityEngine;
using TMPro; // Required for TextMeshPro components

public class ScoreManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText; // UI text to display the score
    public TextMeshProUGUI highScoreText; // UI text to display the high score

    private int currentScore = -1; // Current score
    private int highScore = 0;

    private void Start()
    {
        // Load high score from PlayerPrefs
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        UpdateScoreUI();
    }

    public void AddScore(int amount)
    {
        currentScore += amount;

        // Save current score to PlayerPrefs
        PlayerPrefs.SetInt("CurrentScore", currentScore);

        // Update high score if necessary
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
        }

        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        // Update UI if assigned
        if (scoreText != null)
        {
            scoreText.text = "Score: " + currentScore;
        }

        if (highScoreText != null)
        {
            highScoreText.text = "High Score: " + highScore;
        }
    }

    public void ClearHighScore()
    {
        // Set the high score in PlayerPrefs to 0
        PlayerPrefs.SetInt("HighScore", 0);
        PlayerPrefs.Save(); // Make sure to save the changes
        highScore = 0; // Reset the in-game variable as well
        UpdateScoreUI(); // Update UI to reflect the cleared high score
        Debug.Log("High Score cleared!");
    }

    public int CurrentScore // Property to access current score
    {
        get { return currentScore; }
    }
}
