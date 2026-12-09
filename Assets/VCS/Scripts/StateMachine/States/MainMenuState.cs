using UnityEngine.SceneManagement;

public class MainMenuState : IState
{
    private const string MENU_SCENE_NAME = "MainMenu";
    private readonly SaveManager saveManager;

    // VContainer сам передаст сюда SaveManager и любые другие сервисы
    public MainMenuState(SaveManager _saveManager)
    {
        saveManager = _saveManager;
    }

    public void Enter()
    {
        if (SceneManager.GetActiveScene().name != MENU_SCENE_NAME)
        {
            SceneManager.LoadSceneAsync(MENU_SCENE_NAME);
        }
    }

    public void Tick()
    {
        // Логика, которая крутится каждый кадр, пока игрок в меню (если нужна)
    }

    public void Exit()
    {
        // Действия при выходе из меню
        saveManager.SaveGame();
    }
}