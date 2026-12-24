using UnityEngine;
using UnityEngine.UI;
using VContainer;

public class Settings_Graphics_VSync : MonoBehaviour
{
    [Header("UI Links")]
    [SerializeField] private UI_Button toggleButton;
    [SerializeField] private Image checkmarkImage;
    [SerializeField] private Sprite enabledSprite;
    [SerializeField] private Sprite disabledSprite;

    private GraphicsManager graphicsManager;

    [Inject]
    public void Construct(GraphicsManager _graphicsManager)
    {
        graphicsManager = _graphicsManager;
    }

    private void OnEnable()
    {
        if (toggleButton != null)
        {
            toggleButton.AddListener(OnToggleClicked);
        }

        if (graphicsManager != null)
        {
            graphicsManager.OnGraphicsChanged += UpdateVisual;
            UpdateVisual();
        }
    }

    private void Start()
    {
        UpdateVisual();
    }

    private void OnDisable()
    {
        if (toggleButton != null)
        {
            toggleButton.RemoveListener(OnToggleClicked);
        }

        if (graphicsManager != null)
        {
            graphicsManager.OnGraphicsChanged -= UpdateVisual;
        }
    }

    private void OnToggleClicked()
    {
        if (graphicsManager != null)
        {
            graphicsManager.SetVSync(!graphicsManager.IsVSyncEnabled);
        }
    }

    private void UpdateVisual()
    {
        if (graphicsManager != null && checkmarkImage != null)
        {
            checkmarkImage.sprite = graphicsManager.IsVSyncEnabled ? enabledSprite : disabledSprite;
        }
    }
}
