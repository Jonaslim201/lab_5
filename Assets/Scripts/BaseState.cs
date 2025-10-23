using UnityEngine;

public abstract class BaseState : ScriptableObject
{
    public virtual void OnEnter(StateController controller) { }
    public virtual void OnExit(StateController controller) { }
    public virtual void UpdateState(StateController controller) { }
    public virtual void FixedUpdateState(StateController controller) { }
}