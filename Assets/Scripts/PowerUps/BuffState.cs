using UnityEngine;

[CreateAssetMenu(fileName = "BuffState", menuName = "State Machine/Buff State")]
public class BuffState : BaseState
{
    [Header("Physical Properties")]
    public Vector3 sizeMultiplier = Vector3.one;
    public float speedModifier = 1.0f;
    public float jumpModifier = 1.0f;

    [Header("Special Abilities")]
    public bool grantsInvincibility = false;
    public bool grantsFireball = false;

    [Header("State Type")]
    public PlayerState playerState;

    public override void OnEnter(StateController controller)
    {
        if (controller is BuffStateController buffController)
        {
            buffController.ApplyBuffEffects(this);
        }
    }

    public override void OnExit(StateController controller)
    {
        if (controller is BuffStateController buffController)
        {
            buffController.RemoveBuffEffects(this);
        }
    }
}