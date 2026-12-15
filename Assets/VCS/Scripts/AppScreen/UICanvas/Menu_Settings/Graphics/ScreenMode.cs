using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;
using TMPro;
using VContainer;

public class Settings_Graphics_ScreenMode : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown screenModeDropdown;
    [SerializeField] private LocalizedString[] localizedModeNames;

    private GraphicsManager graphicsManager;

    [Inject]
    public void Construct(GraphicsManager _graphicsManager)
    {
        graphicsManager = _graphicsManager;
    }

    private void OnEnable()
    {
        screenModeDropdown.onValueChanged.AddListener(OnDropdownChanged);
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        UpdateDropdownOptions();
    }

    private void Start()
    {
        UpdateDropdownOptions();
    }

    private void OnDisable()
    {
        screenModeDropdown.onValueChanged.RemoveListener(OnDropdownChanged);
        LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;
    }

    private void OnLocaleChanged(Locale _newLocale)
    {
        UpdateDropdownOptions();
    }
    private void UpdateDropdownOptions()
    {
        if (screenModeDropdown != null 
            && localizedModeNames != null)
        {
            var _options = new List<string>(localizedModeNames.Length);

            foreach (var _locString in localizedModeNames)
            {
                _options.Add(_locString.GetLocalizedString());
            }

            screenModeDropdown.ClearOptions();
            screenModeDropdown.AddOptions(_options);

            if (graphicsManager != null)
            {
                screenModeDropdown.SetValueWithoutNotify(graphicsManager.ScreenModeIndex);
            }

            screenModeDropdown.RefreshShownValue();
        }
    }
    private void OnDropdownChanged(int _index)
    {
        graphicsManager?.SetScreenMode(_index);
    }
}
