using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameSession : MonoBehaviour
{
    [SerializeField] private PlayerSettings settings;
    [SerializeField] private GameSettings gameSettings;

    public static GameSession Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void ProcessPlayerDeath()
    {
        if (settings.playerLives <= 0)
        {
            StartCoroutine(ResetGameSessionWithDelay());
        }
        else
        {
            StartCoroutine(RestartCurrentLevelWithDelay());
        }
    }

    private IEnumerator RestartCurrentLevelWithDelay()
    {
        yield return new WaitForSeconds(gameSettings.deathSequenceDuration);
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private IEnumerator ResetGameSessionWithDelay()
    {
        yield return new WaitForSeconds(gameSettings.deathSequenceDuration);
        GameOverManager.Instance.ShowEndScreen(false);
        settings.playerLives = 3;
    }

    public void ResetPlayerLives()
    {
        settings.playerLives = settings.defaultLives;
    }

}
