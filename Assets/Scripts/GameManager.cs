using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("ScriptableObject References")]
    public GameState gameState;
    public RuntimeReferences runtimeReferences;

    [Header("Game Events")]
    public GameEvent onGameStart;
    public GameEvent onGameOver;
    public GameEvent onGameRestart;

    private void Start()
    {
        if (runtimeReferences.playerStateController == null)
            runtimeReferences.playerStateController = FindAnyObjectByType<PlayerStateController>();

        if (runtimeReferences.playerMovement == null)
            runtimeReferences.playerMovement = FindAnyObjectByType<PlayerMovement>();

        StartGame();
    }

    public void StartGame()
    {
        gameState.isGameOver = false;
        if (onGameStart != null)
            onGameStart.Raise();
    }

    public void GameOver()
    {
        if (gameState.isGameOver) return;

        gameState.isGameOver = true;
        if (onGameOver != null)
            onGameOver.Raise();
    }

    public void RestartGame()
    {
        Debug.Log("Restarting Game...");

        if (runtimeReferences.playerStateController != null)
            runtimeReferences.playerStateController.ResetPlayer();

        if (runtimeReferences.buffStateController != null)
            runtimeReferences.buffStateController.ResetBuffData();

        if (runtimeReferences.playerMovement != null)
            runtimeReferences.playerMovement.SetRestart();

        if (onGameRestart != null)
            onGameRestart.Raise();

        gameState.ResetState();
    }

    public void OnPlayerDied()
    {
        GameOver();
    }
}