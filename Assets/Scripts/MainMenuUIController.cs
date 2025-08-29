using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuUIController : MonoBehaviour
{
    [SerializeField] private Button playButton;

    private void Start()
    {
        playButton.onClick.AddListener(OnPlayButtonPressed);
    }

    private void OnPlayButtonPressed()
    {
        //CoinManager.Instance.ClearAllCollectedCoinData();
        GameSession.Instance.ResetPlayerLives();
        SceneManager.LoadScene(1);
    }
}
