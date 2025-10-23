using UnityEngine;

[CreateAssetMenu(fileName = "PlayerState", menuName = "State Machine/Player State")]
public class PlayerState : BaseState
{
    [Header("Visual Properties")]
    public Color playerColor = Color.white;
    public Sprite stateSprite;

    public override void OnEnter(StateController controller)
    {
        if (controller is PlayerStateController playerController)
        {
            playerController.UpdateVisuals(playerColor, stateSprite);
        }
    }
}