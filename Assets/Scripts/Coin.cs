using UnityEngine;

[RequireComponent(typeof(SpriteRenderer), typeof(Collider2D))]
public class Coin : MonoBehaviour
{
    private bool isCollected = false;
    private SpriteRenderer spriteRenderer;
    private Collider2D triggerCollider;
    [SerializeField] private AudioClip collectSound;
    private AudioSource audioSource;

    public float floatUpDistance = 1f;
    public float duration = 0.5f;

    [SerializeField] private string coinId;

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        triggerCollider = GetComponent<Collider2D>();
        audioSource = GetComponent<AudioSource>();

        if (string.IsNullOrEmpty(coinId))
        {
            GenerateUniqueId();
        }
        
        if (CoinManager.Instance.IsCoinCollected(coinId))
        {
            Destroy(gameObject);
        }
    }

    private void GenerateUniqueId()
    {
        string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        Vector3 pos = transform.position;
        coinId = $"{sceneName}_x{pos.x:F2}_y{pos.y:F2}";
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCollected) return;

        if (other.CompareTag("Player"))
        {
            if (collectSound != null && audioSource != null)
            {
                audioSource.PlayOneShot(collectSound);
            }
            isCollected = true;
            triggerCollider.enabled = false;
            CoinManager.Instance.TryCollectCoin(coinId); 
            StartCoroutine(FloatUpAndFadeOut());
        }
    }

    private System.Collections.IEnumerator FloatUpAndFadeOut()
    {
        Vector3 startPos = transform.position;
        Vector3 targetPos = startPos + Vector3.up * floatUpDistance;

        float elapsed = 0f;
        Color startColor = spriteRenderer.color;

        while (elapsed < duration)
        {
            float t = elapsed / duration;
            transform.position = Vector3.Lerp(startPos, targetPos, t);
            spriteRenderer.color = new Color(startColor.r, startColor.g, startColor.b, 1 - t);

            elapsed += Time.deltaTime;
            yield return null;
        }

         if (audioSource != null && collectSound != null)
        {
            yield return new WaitForSeconds(collectSound.length);
        }

        Destroy(gameObject);
    }
}
