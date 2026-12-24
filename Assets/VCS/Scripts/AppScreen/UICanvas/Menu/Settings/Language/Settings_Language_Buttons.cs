using System;
using UnityEngine;
using VContainer;

public class Settings_Language_Buttons : MonoBehaviour
{
    [Serializable]
    public struct LanguageButtonBinding
    {
        public LanguageConfig config;
        public UI_Button button;
    }

    [SerializeField] private LanguageButtonBinding[] languageButtons;

    private LocalizationManager localizationManager;

    [Inject]
    public void Construct(LocalizationManager _localizationManager)
    {
        localizationManager = _localizationManager;
    }

    private void OnEnable()
    {
        foreach (var _item in languageButtons)
        {
            if (_item.button != null
                && _item.config != null)
            {
                var _localeCode = _item.config.LocaleCode;
                _item.button.AddListener(() => localizationManager.ChangeLanguage(_localeCode));
            }
        }
    }

    private void OnDisable()
    {
        foreach (var _item in languageButtons)
        {
            _item.button?.OnClick.RemoveAllListeners();
        }
    }
}
