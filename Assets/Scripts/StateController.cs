using UnityEngine;

public abstract class StateController : MonoBehaviour
{
    public ScriptableObject currentState { get; protected set; }

    public virtual void ChangeState(ScriptableObject newState) { }

    public virtual void UpdateState() { }

    public virtual void FixedUpdateState() { }
}