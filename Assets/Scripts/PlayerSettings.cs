using UnityEngine;

[CreateAssetMenu(fileName = "PlayerSettings", menuName = "Configs/Player Settings")]
public class PlayerSettings : ScriptableObject
{
    public float moveSpeed = 5f;
    public float jumpForce = 20f;
    public float groundCheckRadius = 0.3f;
    public float wallCheckRadius = 0.1f;
    public float ladderCheckRadius = 0.1f;
    public float defaultGravity = 4f;
    public int playerLives = 3;
    public int defaultLives = 3;
}