using UnityEngine;
using VContainer;

// Паттерн MVP (Model-View-Presenter)
// Menu_Main - это Presenter (контроллер).
// Он связывает элементы интерфейса с игровой логикой (запуск игры, выход и т.д.)

public class Menu_Settings_Buttons : MonoBehaviour
{
    [SerializeField] private UI_Button audioButton;
    [SerializeField] private UI_Button controlsButton;
    [SerializeField] private UI_Button graphicsButton;    
    [SerializeField] private UI_Button languageButton;
    [SerializeField] private UI_Button backButton;

    private StateMachine gameStateMachine;

    [Inject]
    public void Construct(StateMachine _stateMachine)
    {
        gameStateMachine = _stateMachine;
    }

    private void OnEnable()
    {
        audioButton.OnClick.AddListener(HandleAudioButtonPressed);
        controlsButton.OnClick.AddListener(HandleControlsButtonPressed);
        graphicsButton.OnClick.AddListener(HandleGraphicsButtonPressed);        
        languageButton.OnClick.AddListener(HandleLanguageButtonPressed);
        backButton.OnClick.AddListener(HandleBackButtonPressed);
    }

    private void OnDisable()
    {
        audioButton.OnClick.RemoveListener(HandleAudioButtonPressed);        
        controlsButton.OnClick.RemoveListener(HandleControlsButtonPressed);
        graphicsButton.OnClick.RemoveListener(HandleGraphicsButtonPressed);
        languageButton.OnClick.RemoveListener(HandleLanguageButtonPressed);
        backButton.OnClick.RemoveListener(HandleBackButtonPressed);
    }

    // В MVP подобные классы выступают в роли Контроллера.
    // Его ЕДИНСТВЕННАЯ обязанность — координировать работу меню.
    // Поэтому наличие "разношёрстных" методов
    // не противоречит Single Responsibility Principle (SRP)

    private void HandleAudioButtonPressed()
    {
        //  Открытие Меню настроек звука
    }

    private void HandleControlsButtonPressed()
    {
        //  Открытие Меню настроек управления
    }

    private void HandleGraphicsButtonPressed()
    {
        //  Открытие Меню настроек графики
    }    

    private void HandleLanguageButtonPressed()
    {
        //  Открытие Меню настроек языка
    }

    private void HandleBackButtonPressed()
    {
        //  Открытие Меню настроек языка
    }
}
