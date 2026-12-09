using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    private PlayerInput _playerInput;
    private Combatant _combatant;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _combatant = GetComponent<Combatant>();
    }

    private void OnEnable()
    {
        _playerInput.onActionTriggered += OnAction;
    }

    private void OnDisable()
    {
        _playerInput.onActionTriggered -= OnAction;
    }

    private void OnAction(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move":
                _combatant.Motor.SetMoveInput(
                    context.ReadValue<Vector2>());
                break;

            case "Look":
                _combatant.Aim.SetLookInput(
                    context.ReadValue<Vector2>());
                break;

            case "Jump":
                if (context.performed)
                {
                    _combatant.Motor.Jump();
                }
                break;
        }
    }
}
