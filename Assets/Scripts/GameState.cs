using UnityEngine;

[CreateAssetMenu(fileName = "GameState", menuName = "Game Architecture/Game State")]
public class GameState : ScriptableObject
{
    [Header("Game State")]
    public bool isGameOver;

    [Header("Player Stats")]
    public int score = 0;

    public void ResetState()
    {
        isGameOver = false;
        score = 0;
    }

    public void AddScore(int points)
    {
        score += points;
        Debug.Log($"Score increased to: {score}");
    }

    private void OnEnable()
    {
        ResetState();
    }
}