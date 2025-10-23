using UnityEngine;

[CreateAssetMenu(fileName = "BuffPersistenceData", menuName = "Game Architecture/Buff Persistence Data")]
public class BuffPersistenceData : ScriptableObject
{
    [Header("Current Buff State")]
    [SerializeField] BuffState normalBuffState;
    public BuffState activeBuffType;
    public float remainingBuffTime = 0f;
    public bool hasActiveBuff = false;

    private void OnEnable()
    {
        ResetBuffState();
    }

    public void UpdateBuffState(BuffState buffType, float timeRemaining, bool isActive)
    {
        activeBuffType = buffType;
        remainingBuffTime = timeRemaining;
        hasActiveBuff = isActive;
    }

    public void ResetBuffState()
    {
        Debug.Log("BuffPersistenceData: Resetting buff state to normal.");
        activeBuffType = normalBuffState;
        remainingBuffTime = 0f;
        hasActiveBuff = false;
    }
}