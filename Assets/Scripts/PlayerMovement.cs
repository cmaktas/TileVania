using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public Transform wallCheckLeft;
    public Transform wallCheckRight;
    public Transform ladderCheck;
    public Transform groundCheck;

    private bool isTouchingWallLeft;
    private bool isTouchingWallRight;
    private bool isTouchingLadder;
    private bool isGrounded;

    [SerializeField] private AudioClip mushroomJumpAudio;
    [SerializeField] private AudioClip playerJumpAudio;
    private AudioSource audioSource;
    
    private LayerMask MushroomLayer => LayerMasks.GetMask(LayerMasks.Layer.Mushroom);
    private LayerMask LadderLayer => LayerMasks.GetMask(LayerMasks.Layer.Ladder);
    private LayerMask GroundLayer => LayerMasks.GetMask(LayerMasks.Layer.Ground);

    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private PlayerSettings settings;
    [SerializeField] private PlayerInputReader inputReader;

    private float lastBounceSoundTime = -1f;
    private float bounceSoundCooldown = 0.2f;

    void Start()
    {
        playerRigidbody.gravityScale = settings.defaultGravity;
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;
        HandleChecks();
        HandleJump();
        HandleMovement();
        UpdateAnimations();
    }

    void HandleChecks()
    {
        CheckIfGrounded();
        CheckIfTouchingWall();
        CheckIfTouchingLadder();
    }

    void HandleMovement()
    {
        Run();
        FlipSprite();
        ClimbLadder();
    }

    void Run()
    {
        float targetVelocityX = inputReader.MoveInput.x * settings.moveSpeed;
        if ((isTouchingWallRight && targetVelocityX > 0) || (isTouchingWallLeft && targetVelocityX < 0))
        {
            targetVelocityX = 0f;
        }
        playerRigidbody.linearVelocity = new Vector2(targetVelocityX, playerRigidbody.linearVelocity.y);
    }

    void HandleJump()
    {
        if (isGrounded && inputReader.JumpPressed)
        {
            if (playerJumpAudio != null && audioSource != null)
            {
                audioSource.PlayOneShot(playerJumpAudio);
            }

            playerRigidbody.linearVelocity = new Vector2(playerRigidbody.linearVelocity.x, 0f);
            playerRigidbody.AddForce(Vector2.up * settings.jumpForce, ForceMode2D.Impulse);
            inputReader.ResetJump();
        }
    }

    void ClimbLadder()
    {
        bool isClimbing = isTouchingLadder && Mathf.Abs(inputReader.MoveInput.y) > 0.1f;

        if (isClimbing)
        {
            playerRigidbody.gravityScale = 0f;
            playerRigidbody.linearVelocity = new Vector2(
                playerRigidbody.linearVelocity.x,
                inputReader.MoveInput.y * settings.moveSpeed
            );
        }
        else if (isTouchingLadder)
        {
            playerRigidbody.gravityScale = 0f;
            playerRigidbody.linearVelocity = new Vector2(playerRigidbody.linearVelocity.x, 0f);
        }
        else
        {
            playerRigidbody.gravityScale = 4f;
        }
    }

    void CheckIfGrounded()
    {
        isGrounded = Physics2D.OverlapCircle(groundCheck.position, settings.groundCheckRadius, GroundLayer);
    }

    void CheckIfTouchingWall()
    {
        isTouchingWallLeft = Physics2D.OverlapCircle(wallCheckLeft.position, settings.wallCheckRadius, GroundLayer);
        isTouchingWallRight = Physics2D.OverlapCircle(wallCheckRight.position, settings.wallCheckRadius, GroundLayer);
    }

    void CheckIfTouchingLadder()
    {
        isTouchingLadder = Physics2D.OverlapCircle(ladderCheck.position, settings.ladderCheckRadius, LadderLayer);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.gameObject.layer == LayerMask.NameToLayer("Mushroom"))
        {
            if (playerRigidbody.linearVelocity.y > 0.1f)
            {
                 if (Time.time - lastBounceSoundTime > bounceSoundCooldown)
                {
                    audioSource.PlayOneShot(mushroomJumpAudio);
                    lastBounceSoundTime = Time.time;
                }
            }
        }
    }

    void FlipSprite()
    {
        if (inputReader.MoveInput.x != 0)
        {
            spriteRenderer.flipX = inputReader.MoveInput.x < 0;
        }
    }

    void UpdateAnimations()
    {
        bool isInAir = !isGrounded && !isTouchingLadder;
        bool isRunning = Mathf.Abs(inputReader.MoveInput.x) > 0.01f && isGrounded && !isTouchingLadder;
        bool isClimbing = isTouchingLadder;
        float climbSpeed = isClimbing ? inputReader.MoveInput.y : 0f;

        playerAnimator.SetBool(AnimatorHashes.Get(AnimatorHashes.AnimParam.IsRunning), isRunning);
        playerAnimator.SetBool(AnimatorHashes.Get(AnimatorHashes.AnimParam.IsJumping), isInAir);
        playerAnimator.SetBool(AnimatorHashes.Get(AnimatorHashes.AnimParam.IsClimbing), isClimbing);
        playerAnimator.SetFloat(AnimatorHashes.Get(AnimatorHashes.AnimParam.ClimbSpeed), climbSpeed);
    }
/*
    void OnEnable()
    {
        if (inputReader != null)
            inputReader.OnAttackPerformed.AddListener(HandleAttack);
    }

    void OnDisable()
    {
        if (inputReader != null)
            inputReader.OnAttackPerformed.RemoveListener(HandleAttack);
    }

    private void HandleAttack()
    {
        Debug.Log("Player received attack input");

        // Animasyonu başlat
        playerAnimator.SetTrigger(AnimatorHashes.Get(AnimatorHashes.AnimParam.Attack));
        playerAnimator.SetBool(AnimatorHashes.Get(AnimatorHashes.AnimParam.IsRunning), true);
    }
*/
    void OnDrawGizmosSelected()
    {
        if (wallCheckLeft != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(wallCheckLeft.position, settings.wallCheckRadius);
        }

        if (wallCheckRight != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(wallCheckRight.position, settings.wallCheckRadius);
        }

        if (groundCheck != null)
        {
            Gizmos.color = Color.green;
            Gizmos.DrawWireSphere(groundCheck.position, settings.groundCheckRadius);
        }

        if (ladderCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(ladderCheck.position, settings.ladderCheckRadius);
        }
    }

}
