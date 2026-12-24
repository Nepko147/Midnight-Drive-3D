using UnityEngine;
using TMPro;
using VContainer;

public class Settings_Graphics_FrameRate : MonoBehaviour
{
    [SerializeField] private TMP_InputField fpsInputField;

    private GraphicsManager graphicsManager;

    [Inject]
    public void Construct(GraphicsManager _graphicsManager)
    {
        graphicsManager = _graphicsManager;
    }

    private void Awake()
    {
        if (fpsInputField != null)
        {
            // Разрешаем вводить только целые числа
            fpsInputField.contentType = TMP_InputField.ContentType.IntegerNumber;
        }
    }

    private void OnEnable()
    {
        if (fpsInputField != null)
        {
            fpsInputField.onEndEdit.AddListener(OnEndEdit);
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
        if (fpsInputField != null)
        {
            fpsInputField.onEndEdit.RemoveListener(OnEndEdit);
        }

        if (graphicsManager != null)
        {
            graphicsManager.OnGraphicsChanged -= UpdateVisual;
        }
    }

    private void OnEndEdit(string _input)
    {
        if (graphicsManager != null) 
        {
            // Если поле оставили пустым — передаём 0 (снимаем лимит)
            if (string.IsNullOrWhiteSpace(_input))
            {
                graphicsManager.SetTargetFrameRate(0);
            }
            else if (int.TryParse(_input, out int _parsedFps))
            {
                graphicsManager.SetTargetFrameRate(_parsedFps);
            }
            else
            {
                // Если поле оставили пустым или ввели мусор — возвращаем текущее значение
                UpdateVisual();
            }
        }
    }

    private void UpdateVisual()
    {
        if (graphicsManager != null 
            && fpsInputField != null)
        {
            bool _isEditable = graphicsManager.IsFrameRateEditable;
            fpsInputField.interactable = _isEditable;

            if (!_isEditable)
            {
                // Пока включён V-Sync — очищаем поле (будет виден Placeholder)
                fpsInputField.SetTextWithoutNotify(string.Empty);
            }
            else
            {
                // Когда V-Sync выключен — возвращаем сохранённое ранее число (если оно > 0)
                int _fps = graphicsManager.TargetFrameRate;
                string _displayText = _fps > 0 ? _fps.ToString() : string.Empty;
                fpsInputField.SetTextWithoutNotify(_displayText);
            }
        }
    }
}
