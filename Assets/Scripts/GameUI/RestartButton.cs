using UnityEngine;

public class RestartButton : MonoBehaviour
{
    [SerializeField]
    public GameManager gameManager;

    public void OnRestartButtonPressed()
    {
        if (gameManager != null)
        {
            gameManager.RestartGame();
        }
    }
}