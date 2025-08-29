using UnityEngine;

[CreateAssetMenu(fileName = "GameSettings", menuName = "Configs/GameSettings")]
public class GameSettings : ScriptableObject
{
    [Header("Death Settings")]
    public float deathSequenceDuration = 1.5f;
}
