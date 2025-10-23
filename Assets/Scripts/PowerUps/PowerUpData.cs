using UnityEngine;

[CreateAssetMenu(fileName = "PowerUpData", menuName = "Game Architecture/PowerUp Data")]
public class PowerUpData : ScriptableObject
{
    public string powerUpName;
    public float duration = 5f;
    public BuffState targetState;
    public AudioClip collectionSound;
}