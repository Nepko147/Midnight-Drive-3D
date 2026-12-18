using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using TMPro;
using VContainer;

public class Settings_Input_Row : MonoBehaviour
{
    [Header("Action Settings")]
    [SerializeField] private InputActionReference actionReference;
    [Tooltip("Индекс привязки (обычно 0, для составных осей 2D Vector: 1 - Up, 2 - Down, 3 - Left, 4 - Right)")]
    [SerializeField] private int bindingIndex = 0;

    [Header("UI Links")]
    [SerializeField] private LocalizeStringEvent actionTitleLocalizer;
    [SerializeField] private UI_Button rebindButton;
    [SerializeField] private TMP_Text keyNameText;
    [SerializeField] private LocalizedString waitingForInputText; // Локализованная строка "Press any key..."

    private InputManager inputManager;
    private bool isRebinding;

    [Inject]
    public void Construct(InputManager _inputManager)
    {
        inputManager = _inputManager;
    }

    public void Setup(LocalizedString _title, InputActionReference _actionRef, int _bindingIndex)
    {
        actionReference = _actionRef;
        bindingIndex = _bindingIndex;

        if (actionTitleLocalizer != null 
            && _title != null
            && !_title.IsEmpty)
        {
            actionTitleLocalizer.StringReference = _title;
            actionTitleLocalizer.RefreshString();
        }

        UpdateVisual();
    }

    private void OnEnable()
    {
        if (rebindButton != null)
        {
            rebindButton.AddListener(OnRebindButtonClicked);
        }

        if (inputManager != null)
        {
            inputManager.OnBindingsChanged += UpdateVisual;
            UpdateVisual();
        }
    }

    private void Start()
    {
        UpdateVisual();
    }

    private void OnDisable()
    {
        if (rebindButton != null)
        {
            rebindButton.RemoveListener(OnRebindButtonClicked);
        }

        if (inputManager != null)
        {
            inputManager.OnBindingsChanged -= UpdateVisual;
        }
    }

    private void OnRebindButtonClicked()
    {
        if (inputManager != null 
            && !isRebinding)
        {
            isRebinding = true;

            // Показываем локализованный текст "Нажмите клавишу..."
            if (keyNameText != null 
                && waitingForInputText != null 
                && !waitingForInputText.IsEmpty)
            {
                keyNameText.text = waitingForInputText.GetLocalizedString();
            }

            inputManager.StartRebind(
                actionReference,
                bindingIndex,
                _onComplete: () =>
                {
                    isRebinding = false;
                    UpdateVisual();
                },
                _onCancel: () =>
                {
                    isRebinding = false;
                    UpdateVisual();
                }
            );
        }
    }

    private void UpdateVisual()
    {
        if (inputManager != null
            && keyNameText != null
            && !isRebinding) 
        {
            keyNameText.text = inputManager.GetBindingDisplayString(actionReference, bindingIndex);
        }
    }
}
