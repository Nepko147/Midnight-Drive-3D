using UnityEngine;
using VContainer;
using VContainer.Unity;
using UnityEngine.InputSystem;

// Данный класс живёт на протяжении всей игры.
// Он нужен для хранения глобальных сервисов/менеджеров/состояний.
// Да, он и нарушает принцип Open/Closed, но это так и задумано.
// В паттерне Dependency Injection есть понятие Composition Root (Корень композиции)
// — это единственное место в проекте, которое обязано знать обо всех деталях системы,
// чтобы собрать их вместе. И как бонус:
// Это работает мгновенно, защищено от вырезания кода при компиляции (IL2CPP),
// наглядно показывает любому разработчику, из каких модулей состоит игра.
public class LifetimeScope_Root : LifetimeScope
{
    [SerializeField] private AudioManager audioManagerPrefab;
    [SerializeField] private LocalizationManager localizationManagerPrefab;
    [SerializeField] private InputActionAsset gameInputActions;

    protected override void Configure(IContainerBuilder _builder)
    {
        // 1. Базовые сервисы
        _builder.Register<ISaveService, JsonSaveService>(Lifetime.Singleton);
        _builder.Register<SaveManager>(Lifetime.Singleton);
        _builder.Register<GraphicsManager>(Lifetime.Singleton).AsSelf();
        _builder.RegisterInstance(gameInputActions);
        _builder.Register<InputManager>(Lifetime.Singleton).AsSelf();

        // 2. MonoBehaviour-Менеджеры
        _builder.RegisterComponentInNewPrefab(audioManagerPrefab, Lifetime.Singleton)
               .DontDestroyOnLoad();
        _builder.RegisterComponentInNewPrefab(localizationManagerPrefab, Lifetime.Singleton)
               .DontDestroyOnLoad();

        // 3. Глобальная StateMachine (подписывается на Update через ITickable)
        _builder.Register<StateMachine>(Lifetime.Singleton)
                .AsSelf()
                .AsImplementedInterfaces();

        // 4. Состояния Состояния игры
        _builder.Register<MainMenuState>(Lifetime.Singleton).As<IExitableState>();
        // Позже сюда добавятся новые состояния. Например:
        // _builder.Register<GameplayState>(Lifetime.Singleton).As<IExitableState>();

        // 5. Точка входа всего приложения (запустится автоматически при старте)
        _builder.RegisterEntryPoint<GameBootstrapper>();
    }
}
