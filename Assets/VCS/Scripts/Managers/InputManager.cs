using System;
using UnityEngine.InputSystem;

public class InputManager : ISaveable
{
    private const string INPUT_SAVE_KEY = "input_bindings";
    public string SaveKey => INPUT_SAVE_KEY;

    private readonly SaveManager saveManager;
    private readonly InputActionAsset inputActions;
    private InputActionRebindingExtensions.RebindingOperation rebindOperation;

    public event Action OnBindingsChanged;

    // VContainer сам передаст SaveManager и InputActionAsset
    public InputManager(SaveManager _saveManager, InputActionAsset _inputActions)
    {
        saveManager = _saveManager;
        inputActions = _inputActions;

        saveManager.Register(this);
        inputActions.Enable();
    }

    // При помощи этого метода игровые объекты "получают управление"
    public InputAction GetAction(InputActionReference _actionRef)
    {
        return ResolveAction(_actionRef);
    }

    // Вспомогательный метод: достаёт актуальный InputAction из нашего ассета по ссылке
    private InputAction ResolveAction(InputActionReference _actionRef)
    {
        InputAction _inputAction;

        if (_actionRef != null 
            && _actionRef.action != null) 
        {
            _inputAction = inputActions.FindAction(_actionRef.action.id);
        }
        else
        {
            _inputAction = null; 
        }

        return _inputAction;
    }

    // Получиение строки для названия текущей клавиши для UI (например, "W", "Space", "Left Arrow")
    public string GetBindingDisplayString(InputActionReference _actionRef, int _bindingIndex = 0)
    {
        InputAction _action = ResolveAction(_actionRef);

        string _displayString;

        if (_action == null 
            || _bindingIndex < 0 
            || _bindingIndex >= _action.bindings.Count)
        {
            _displayString = "—";
        }
        else
        {
            _displayString = _action.GetBindingDisplayString(_bindingIndex, InputBinding.DisplayStringOptions.DontUseShortDisplayNames);
        }

        return _displayString;
    }

    // Запуск ожидания нажатия новой клавиши
    public void StartRebind(InputActionReference _actionRef, int _bindingIndex, Action _onComplete, Action _onCancel = null)
    {
        InputAction _action = ResolveAction(_actionRef);

        if (_action == null 
            || _bindingIndex < 0 
            || _bindingIndex >= _action.bindings.Count)
        {
            _onCancel?.Invoke();
        }
        else
        {
            // Останавливаем предыдущую операцию, если она была запущена
            rebindOperation?.Cancel();

            // На время переназначения действие нужно выключить (требование Unity Input System)
            _action.Disable();

            rebindOperation = _action.PerformInteractiveRebinding(_bindingIndex)
                // Игнорируем движение мыши, чтобы случайный сдвиг курсора не забился как клавиша
                .WithControlsExcluding("<Mouse>/position")
                .WithControlsExcluding("<Mouse>/delta")
                // Клавиша Escape отменяет переназначение
                .WithCancelingThrough("<Keyboard>/escape")
                .OnMatchWaitForAnother(0.1f)
                .OnComplete(_operation =>
                {
                    FinishRebind(_action);
                    saveManager.SaveGame();
                    OnBindingsChanged?.Invoke();
                    _onComplete?.Invoke();
                })
                .OnCancel(_operation =>
                {
                    FinishRebind(_action);
                    _onCancel?.Invoke();
                });

            rebindOperation.Start();
        }
    }

    // Сброс всех клавиш на значения по умолчанию
    public void ResetAllBindings()
    {
        inputActions.RemoveAllBindingOverrides();
        saveManager.SaveGame();
        OnBindingsChanged?.Invoke();
    }

    private void FinishRebind(InputAction _action)
    {
        rebindOperation?.Dispose();
        rebindOperation = null;
        _action.Enable();
    }

    #region ISaveable

    public string CaptureState()
    {
        return inputActions.SaveBindingOverridesAsJson();
    }

    public void RestoreState(string _stateJson)
    {
        if (!string.IsNullOrEmpty(_stateJson))
        {
            inputActions.LoadBindingOverridesFromJson(_stateJson);
        }
        else
        {
            SetDefaultState();
        }

        OnBindingsChanged?.Invoke();
    }

    public void SetDefaultState()
    {
        inputActions.RemoveAllBindingOverrides();
        OnBindingsChanged?.Invoke();
    }

    #endregion
}
