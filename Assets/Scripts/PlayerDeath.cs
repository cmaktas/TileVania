using System.Collections;
using UnityEngine;

public class PlayerDeath : MonoBehaviour
{
    public float restartDelay = 0f;
    private bool hasDied = false;
    [SerializeField] private PlayerSettings playerSettings;
    [SerializeField] private Animator animator;
    [SerializeField] private Rigidbody2D rigidBody;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private GameObject bloodParticlePrefab;
    [SerializeField] private GameSettings gameSettings;
    [SerializeField] private HealthUIController healthUIController;
    [SerializeField] private AudioClip deathSound;
    private AudioSource audioSource;

    void Start()
    {
        animator = GetComponent<Animator>();
        rigidBody = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (hasDied) return;

        if (other.gameObject.layer == LayerMasks.GetLayerIndex(LayerMasks.Layer.Spikes) ||
            other.gameObject.layer == LayerMasks.GetLayerIndex(LayerMasks.Layer.Water) ||
            other.gameObject.layer == LayerMasks.GetLayerIndex(LayerMasks.Layer.Enemy))
        {
            Die();
        }
    }

    void Die()
    {
        if (deathSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(deathSound);
        }
        hasDied = true;
        playerSettings.playerLives--;
        Instantiate(bloodParticlePrefab, transform.position, Quaternion.identity);

        animator.SetBool(AnimatorHashes.Get(AnimatorHashes.AnimParam.IsDead), true);

        rigidBody.gravityScale = 0.5f;
        rigidBody.linearVelocity = Vector2.zero;

        GetComponent<PlayerMovement>().enabled = false;
        EnemyMovement[] enemies = Object.FindObjectsByType<EnemyMovement>(FindObjectsSortMode.None);

        foreach (EnemyMovement enemy in enemies)
        {
            enemy.StopMovement();
        }
        StartCoroutine(DeathSequence());

        GameSession.Instance.ProcessPlayerDeath();
        
        healthUIController.UpdateHearts(playerSettings.playerLives);
    }

    private IEnumerator DeathSequence()
    {
        float blinkInterval = 0.1f;

        for (int i = 0; i < 5; i++)
        {
            spriteRenderer.enabled = false;
            yield return new WaitForSeconds(blinkInterval);
            spriteRenderer.enabled = true;
            yield return new WaitForSeconds(blinkInterval);
        }
        spriteRenderer.enabled = true;
    }

}
