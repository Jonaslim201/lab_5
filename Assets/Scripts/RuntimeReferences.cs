using UnityEngine;

[CreateAssetMenu(fileName = "RuntimeReferences", menuName = "Game Architecture/Runtime References")]
public class RuntimeReferences : ScriptableObject
{
    [Header("Player References")]
    [HideInInspector] public PlayerStateController playerStateController;
    [HideInInspector] public BuffStateController buffStateController;
    [HideInInspector] public PlayerMovement playerMovement;

    private void OnEnable()
    {
        ClearReferences();
    }

    public void ClearReferences()
    {
        playerStateController = null;
        buffStateController = null;
        playerMovement = null;
    }
}