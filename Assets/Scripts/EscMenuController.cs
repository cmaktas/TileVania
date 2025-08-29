using UnityEngine;
using UnityEngine.UI;

public class EscMenuController  : MonoBehaviour
{
    [SerializeField] private PlayerInputReader inputReader;
    [SerializeField] private Canvas escMenuCanvas;
    [SerializeField] private GamePauseController pauseController;
    [SerializeField] private Button saveButton;

    private void Awake()
    {
        escMenuCanvas.gameObject.SetActive(pauseController.IsPaused);
    }

    private void OnEnable()
    {
        inputReader.OnMenuPressed.AddListener(ToggleMenuVisibility);
    }

    private void OnDisable()
    {
        inputReader.OnMenuPressed.RemoveListener(ToggleMenuVisibility);
    }

    private void ToggleMenuVisibility()
    {
        pauseController.TogglePause();
        escMenuCanvas.gameObject.SetActive(pauseController.IsPaused);
    }

    private void OnSavePressed()
    {
        Debug.Log("Save pressed!");
    }
}
