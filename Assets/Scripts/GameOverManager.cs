using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class GameOverManager : MonoBehaviour
{
    public static GameOverManager Instance;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip victoryAudio;
    [SerializeField] private AudioClip defeatAudio;

    [SerializeField] private GameObject endScreenCanvas;
    [SerializeField] private TextMeshProUGUI endScreenMainText;
    [SerializeField] private TextMeshProUGUI coinCountText;
    [SerializeField] private Button replayButton;
    [SerializeField] private Button nextButton;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        endScreenCanvas.SetActive(false);
    }

    private void Start()
    {
        nextButton.onClick.AddListener(OnNextLevelButtonPressed);
        replayButton.onClick.AddListener(OnReplayButtonPressed);
    }

    public void ShowEndScreen(bool hasWon)
    {

        PlayEndSound(hasWon);

        int collected = CoinManager.Instance.CollectedCoinCount;
        int total = CoinManager.Instance.TotalCoinCount;
        CoinManager.Instance?.ClearCollectedCoinDataForCurrentScene();

        endScreenMainText.text = hasWon ? "Congrats!" : "Game Over";
        coinCountText.text = $"Total coins: {collected}/{total}";

        endScreenCanvas.SetActive(true);
        nextButton.gameObject.SetActive(hasWon &&
        SceneManager.sceneCountInBuildSettings - 1 !=
        SceneManager.GetActiveScene().buildIndex);
        Time.timeScale = 0f;
    }

    public void ShowEndScreenDelayed(float delaySeconds, bool hasWon)
    {
        StartCoroutine(ShowEndScreenDelayedCoroutine(delaySeconds, hasWon));
    }

    private IEnumerator ShowEndScreenDelayedCoroutine(float delaySeconds, bool hasWon)
    {
        yield return new WaitForSecondsRealtime(delaySeconds);
        ShowEndScreen(hasWon);
    }

    public void OnReplayButtonPressed()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    public void OnNextLevelButtonPressed()
    {
        Time.timeScale = 1f;
        int nextSceneIndex = SceneManager.GetActiveScene().buildIndex + 1;

        if (nextSceneIndex < SceneManager.sceneCountInBuildSettings)
        {
            SceneManager.LoadScene(nextSceneIndex);
        }
        else
        {
            SceneManager.LoadScene(0);
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }
    
    private void PlayEndSound(bool hasWon)
    {
        if (audioSource == null) return;

        AudioClip clipToPlay = hasWon ? victoryAudio : defeatAudio;
        if (clipToPlay != null)
        {
            audioSource.PlayOneShot(clipToPlay);
        }
    }

}
