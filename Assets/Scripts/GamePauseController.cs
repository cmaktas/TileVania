using UnityEngine;

public class GamePauseController : MonoBehaviour
{
    [SerializeField] private PlayerInputReader inputReader;
    public bool IsPaused => isPaused;

    private bool isPaused = false;

    void OnEnable()
    {
        inputReader.OnPausePressed.AddListener(TogglePause);
    }

    void OnDisable()
    {
        inputReader.OnPausePressed.RemoveListener(TogglePause);
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;
    }
}
