using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

[CreateAssetMenu(fileName = "PlayerInputReader", menuName = "Input/PlayerInputReader")]
public class PlayerInputReader : ScriptableObject
{
    [SerializeField] private InputActionAsset inputActions;

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction pauseAction;
    private InputAction menuAction;
    private InputAction attackAction;

    public UnityEvent OnPausePressed;
    public UnityEvent OnMenuPressed;
    public UnityEvent OnAttackPerformed;

    public Vector2 MoveInput { get; private set; }
    public bool JumpPressed { get; private set; }

    private void OnEnable()
    {
        moveAction = inputActions.FindAction("Move");
        jumpAction = inputActions.FindAction("Jump");
        pauseAction = inputActions.FindAction("Pause");
        menuAction = inputActions.FindAction("ESCMenu");
        attackAction = inputActions.FindAction("Attack");

        moveAction.performed += ctx => MoveInput = ctx.ReadValue<Vector2>();
        moveAction.canceled += ctx => MoveInput = Vector2.zero;

        jumpAction.performed += ctx => JumpPressed = true;
        jumpAction.canceled += ctx => JumpPressed = false;

        pauseAction.performed += ctx =>
        {
            Debug.Log("Pause action performed");
            OnPausePressed?.Invoke();
        };

        menuAction.performed += ctx =>
        {
            Debug.Log("Menu action performed");
            OnMenuPressed?.Invoke();
        };

        attackAction.performed += ctx =>
        {
            Debug.Log("Attack action performed");
            OnAttackPerformed?.Invoke();
        };

        moveAction.Enable();
        jumpAction.Enable();
        pauseAction.Enable();
        menuAction.Enable();
        attackAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
        jumpAction.Disable();
        pauseAction.Disable();
        menuAction.Disable();
        attackAction.Disable();
    }

    public void ResetJump() => JumpPressed = false;
}
