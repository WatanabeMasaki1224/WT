using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerController : MonoBehaviour
{
    private PlayerInput _playerInput;
    private Combatant _combatant;
    private TriggerUseController _triggerUseController;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
        _combatant = GetComponent<Combatant>();
        _triggerUseController = GetComponent<TriggerUseController>();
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
        string actionName = context.action.name;

        // Moveは入力値が変わった時と、離した時の両方を受け取る。
        if (actionName == "Move")
        {
            if (context.performed)
            {
                _combatant.Motor.SetMoveInput(
                    context.ReadValue<Vector2>());
            }
            else if (context.canceled)
            {
                _combatant.Motor.SetMoveInput(Vector2.zero);
            }

            return;
        }

        // Hold型のサブトリガーは、右クリックを離した時に終了する。
        if (actionName == "SubFire" && context.canceled)
        {
            _triggerUseController.ReleaseHoldUse();
            return;
        }

        // ここから下はボタンを押した時の処理。
        if (!context.performed)
        {
            return;
        }

        switch (actionName)
        {
            case "Jump":
                _combatant.Motor.Jump();
                break;

            case "MainFire":
                Debug.Log(
                    $"メイン発動要求: {_triggerUseController.TryUseMain()}",
                    this);
                break;

            case "SubFire":
                Debug.Log(
                    $"サブ発動要求: {_triggerUseController.TryUseSub()}",
                    this);
                break;

            case "Composite":
                Debug.Log(
                    $"合成弾発動要求: {_triggerUseController.TryUseComposite()}",
                    this);
                break;

            case "SelectMain1":
                SelectMain(1);
                break;
            case "SelectMain2":
                SelectMain(2);
                break;
            case "SelectMain3":
                SelectMain(3);
                break;
            case "SelectMain4":
                SelectMain(4);
                break;

            case "SelectSub1":
                SelectSub(1);
                break;
            case "SelectSub2":
                SelectSub(2);
                break;
            case "SelectSub3":
                SelectSub(3);
                break;
            case "SelectSub4":
                SelectSub(4);
                break;
        }
    }

    private void OnActionTriggered(InputAction.CallbackContext context)
    {
        string actionName = context.action.name;

        if (context.performed)
        {
            switch (actionName)
            {
                case "MainFire":
                    Debug.Log(
                        $"メイン発動要求: {_triggerUseController.TryUseMain()}",
                        this);
                    break;

                case "SubFire":
                    Debug.Log(
                        $"サブ発動要求: {_triggerUseController.TryUseSub()}",
                        this);
                    break;

                case "Composite":
                    Debug.Log(
                        $"合成弾発動要求: {_triggerUseController.TryUseComposite()}",
                        this);
                    break;

                case "SelectMain1":
                    SelectMain(1);
                    break;
                case "SelectMain2":
                    SelectMain(2);
                    break;
                case "SelectMain3":
                    SelectMain(3);
                    break;
                case "SelectMain4":
                    SelectMain(4);
                    break;

                case "SelectSub1":
                    SelectSub(1);
                    break;
                case "SelectSub2":
                    SelectSub(2);
                    break;
                case "SelectSub3":
                    SelectSub(3);
                    break;
                case "SelectSub4":
                    SelectSub(4);
                    break;
            }
        }

        // 右クリックを離したら、Hold型のトリガーを終了する。
        if (actionName == "SubFire" && context.canceled)
        {
            _triggerUseController.ReleaseHoldUse();
        }
    }

    private void SelectMain(int slotNumber)
    {
        bool selected =
            _triggerUseController.TrySelectMainByNumber(slotNumber);

        Debug.Log($"メイン{slotNumber}選択: {selected}", this);
    }

    private void SelectSub(int slotNumber)
    {
        bool selected =
            _triggerUseController.TrySelectSubByNumber(slotNumber);

        Debug.Log($"サブ{slotNumber}選択: {selected}", this);
    }
}
