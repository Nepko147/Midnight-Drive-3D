using UnityEngine;
using VContainer;

public class Settings_Graphics_Brightness : MonoBehaviour
{
    [SerializeField] private UI_Slider brightnessSlider;
    
    private GraphicsManager graphicsManager;

    [Inject]
    public void Construct(GraphicsManager _graphicsManager)
    {
        graphicsManager = _graphicsManager;
    }

    private void OnEnable()
    {
        if (graphicsManager != null)
        {
            brightnessSlider.Value = graphicsManager.BrightnessNormalized;
        }

        if (brightnessSlider != null)
        {
            brightnessSlider.OnValueChanged += OnSliderChanged;
            brightnessSlider.OnInteractionEnded += OnSliderInteractionEnded;
        }
    }

    private void Start()
    {
        // Синхронизируем визуал слайдера при старте сцены
        if (graphicsManager != null && brightnessSlider != null)
        {
            brightnessSlider.Value = graphicsManager.BrightnessNormalized;
        }
    }

    private void OnDisable()
    {
        if (brightnessSlider != null)
        {
            brightnessSlider.OnValueChanged -= OnSliderChanged;
            brightnessSlider.OnInteractionEnded -= OnSliderInteractionEnded;
        }
    }

    private void OnSliderChanged(float _value)
    {
        graphicsManager?.SetBrightness(_value);
    }

    private void OnSliderInteractionEnded()
    {
        graphicsManager?.SaveGraphicsSettings();
    }
}
