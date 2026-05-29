using UnityEngine;
using TMPro; // Required for TextMeshPro components

public class ScoreDisplay : MonoBehaviour
{
    public TextMeshProUGUI scoreText; // Reference to the UI text to display the score
    public TextMeshProUGUI highScoreText; // Reference to the UI text to display the high score

    private void Start()
    {
        // Retrieve the current score from PlayerPrefs
        int currentScore = PlayerPrefs.GetInt("CurrentScore", 0);

        // Display the current score
        if (scoreText != null)
        {
            scoreText.text = "" + currentScore;
        }

        // Retrieve and display the high score
        int highScore = PlayerPrefs.GetInt("HighScore", 0);
        if (highScoreText != null)
        {
            highScoreText.text = "" + highScore;
        }
    }
}
