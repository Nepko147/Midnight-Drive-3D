using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Localization;
using VContainer;
using VContainer.Unity;

public class Settings_Controls_Rows : MonoBehaviour
{
    [Serializable]
    public struct InputActionEntry
    {
        public LocalizedString actionTitle;
        public InputActionReference actionReference;
        public int bindingIndex;
    }

    [Header("Template & Container")]
    [SerializeField] private Settings_Input_Row rowPrefab;
    [SerializeField] private Transform rowsContainer;

    [Header("Controls")]
    [SerializeField] private UI_Button resetToDefaultButton;

    [Header("Actions List")]
    [SerializeField] private InputActionEntry[] actionEntries;

    private IObjectResolver objectResolver;
    private InputManager inputManager;

    [Inject]
    public void Construct(IObjectResolver _objectResolver, InputManager _inputManager)
    {
        objectResolver = _objectResolver;
        inputManager = _inputManager;
    }

    private void OnEnable()
    {
        if (resetToDefaultButton != null)
        {
            resetToDefaultButton.AddListener(OnResetClicked);
        }
    }

    private void Start()
    {
        GenerateRows();
    }

    private void OnDisable()
    {
        if (resetToDefaultButton != null)
        {
            resetToDefaultButton.RemoveListener(OnResetClicked);
        }
    }

    private void GenerateRows()
    {
        if (rowPrefab != null
            && rowsContainer != null
            && actionEntries != null) 
        {
            foreach (var _entry in actionEntries)
            {
                // Создаём строку через VContainer, чтобы сработали все [Inject] внутри префаба
                Settings_Input_Row _rowInstance = objectResolver.Instantiate(rowPrefab, rowsContainer);
                _rowInstance.Setup(_entry.actionTitle, _entry.actionReference, _entry.bindingIndex);
            }
        }
    }

    private void OnResetClicked()
    {
        inputManager?.ResetAllBindings();
    }
}
