using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody2D rigidBody;
    [SerializeField] private Animator enemyAnimator;

    public float moveSpeed = 2f;
    public float detectedSpeed = 10f;
    public float speedTransitionTime = 1f;
    public float playerDetectDistance = 3f;
    public float raycastDistance = 0.1f;
    private float currentSpeed;

    private bool isMovingRight = true;
    private bool playerDetected = false;
    private bool isAttacking = false;
    private bool isPlayerDead = false;

    public Transform wallCheck;
    public Transform groundCheck;
    public Transform playerDetectOrigin;
    
    private LayerMask GroundLayer => LayerMasks.GetMask(LayerMasks.Layer.Ground);
    private LayerMask PlayerLayer => LayerMasks.GetMask(LayerMasks.Layer.Player);
    private LayerMask MushroomLayer => LayerMasks.GetMask(LayerMasks.Layer.Mushroom);

    void Start()
    {
        currentSpeed = moveSpeed;
    }

    void Update()
    {
        if (isPlayerDead)
        {
            return;
        }
        DetectPlayer();
        UpdateSpeed();
        Patrol();
    }

    void UpdateSpeed()
    {
        if (playerDetected)
        {
            currentSpeed = Mathf.Lerp(currentSpeed, detectedSpeed, Time.deltaTime / speedTransitionTime);
        }
        else
        {
            currentSpeed = Mathf.Lerp(currentSpeed, moveSpeed, Time.deltaTime / speedTransitionTime);
        }
    }

    void DetectPlayer()
    {
        Vector2 direction = isMovingRight ? Vector2.right : Vector2.left;

        RaycastHit2D hit = Physics2D.Raycast(playerDetectOrigin.position, direction, playerDetectDistance, PlayerLayer);

        if (hit.collider != null)
        {
            if (!playerDetected)
            {
                isAttacking = true;
                enemyAnimator.SetBool("isAttacking", isAttacking);
            }
            playerDetected = true;
        }
        else
        {
            playerDetected = false;
            isAttacking = false;
            enemyAnimator.SetBool("isAttacking", isAttacking);
        }
    }

    void Patrol()
    {
        bool isGroundAhead = Physics2D.Raycast(groundCheck.position, Vector2.down, raycastDistance, GroundLayer);
        bool isHittingWall = Physics2D.Raycast(wallCheck.position, isMovingRight ? Vector2.right : Vector2.left, raycastDistance, GroundLayer);
        bool isHittingMushroom = Physics2D.Raycast(wallCheck.position, isMovingRight ? Vector2.right : Vector2.left, raycastDistance + 0.2f, MushroomLayer);

        if (!isGroundAhead || isHittingWall || isHittingMushroom)
        {
            Flip();
        }

        float direction = isMovingRight ? 1f : -1f;
        rigidBody.linearVelocity = new Vector2(direction * currentSpeed, rigidBody.linearVelocity.y);
    }

    public void StopMovement()
    {
        isPlayerDead = true;

        currentSpeed = 0f;
        rigidBody.linearVelocity = Vector2.zero;

        playerDetected = false;
        isAttacking = false;
        if (enemyAnimator != null)
        {
            enemyAnimator.SetBool("isAttacking", false);
        }
    }

    void Flip()
    {
        isMovingRight = !isMovingRight;
        Vector3 scale = transform.localScale;
        scale.x *= -1f;
        transform.localScale = scale;
    }

    void OnDrawGizmosSelected()
    {
        if (wallCheck != null)
        {
            Gizmos.color = Color.red;
            Vector3 dir = Vector3.right * (isMovingRight ? 1 : -1);
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + dir * raycastDistance);
        }

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * raycastDistance);
        }

        if (playerDetectOrigin != null)
        {
            Gizmos.color = Color.yellow;
            Vector3 dir = Vector3.right * (isMovingRight ? 1 : -1);
            Gizmos.DrawLine(playerDetectOrigin.position, playerDetectOrigin.position + dir * playerDetectDistance);
        }
    }
}
