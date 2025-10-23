using UnityEngine;
using TMPro;

public class ScoreDisplay : MonoBehaviour
{
    public GameState gameState;
    public TextMeshProUGUI scoreText;

    private int lastScore;

    private void Start()
    {
        UpdateScoreDisplay();
    }

    private void Update()
    {
        if (gameState != null && gameState.score != lastScore)
        {
            UpdateScoreDisplay();
        }
    }

    private void UpdateScoreDisplay()
    {
        if (gameState != null && scoreText != null)
        {
            scoreText.text = $"Score: {gameState.score}";
            lastScore = gameState.score;
        }
    }
}