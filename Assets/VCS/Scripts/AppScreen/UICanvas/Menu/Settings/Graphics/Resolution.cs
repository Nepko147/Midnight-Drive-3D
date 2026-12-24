using System.Collections.Generic;
using UnityEngine;
using TMPro;
using VContainer;

public class Settings_Graphics_Resolution : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown resolutionDropdown;

    private GraphicsManager graphicsManager;

    [Inject]
    public void Construct(GraphicsManager _graphicsManager)
    {
        graphicsManager = _graphicsManager;
    }

    private void OnEnable()
    {
        if (resolutionDropdown != null)
        {
            resolutionDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
        }

        if (graphicsManager != null)
        {
            graphicsManager.OnGraphicsChanged += UpdateVisual;
            UpdateVisual();
        }
    }

    private void Start()
    {
        PopulateDropdown();
        UpdateVisual();
    }

    private void OnDisable()
    {
        if (resolutionDropdown != null)
        {
            resolutionDropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
        }

        if (graphicsManager != null)
        {
            graphicsManager.OnGraphicsChanged -= UpdateVisual;
        }
    }

    private void PopulateDropdown()
    {
        if (resolutionDropdown != null
            && graphicsManager != null) 
        {
            resolutionDropdown.ClearOptions();

            var _options = new List<string>();
            var _resolutions = graphicsManager.AvailableResolutions;

            for (int _i = 0; _i < _resolutions.Count; _i++)
            {
                _options.Add($"{_resolutions[_i].width} x {_resolutions[_i].height}");
            }

            resolutionDropdown.AddOptions(_options);
        }
    }

    private void UpdateVisual()
    {
        if (resolutionDropdown != null 
            && graphicsManager != null) 
        {
            resolutionDropdown.SetValueWithoutNotify(graphicsManager.CurrentResolutionIndex);
            resolutionDropdown.RefreshShownValue();

            // Блокируем дропдаун в режиме "Окно без рамок" и разблокируем в остальных
            resolutionDropdown.interactable = graphicsManager.IsResolutionEditable;
        }
    }

    private void OnDropdownValueChanged(int _index)
    {
        graphicsManager?.SetResolution(_index);
    }
}
