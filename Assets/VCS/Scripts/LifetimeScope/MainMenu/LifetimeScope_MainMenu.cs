using UnityEngine;
using VContainer;
using VContainer.Unity;

public class LifetimeScope_MainMenu : LifetimeScope
{
    [SerializeField] private Menu_Navigation menuNavigation;
    [SerializeField] private MusicAsset menuMusic;

    protected override void Configure(IContainerBuilder _builder)
    {
        if (menuNavigation != null)
        {
            _builder.RegisterComponent(menuNavigation);
        }

        _builder.RegisterEntryPoint<MainMenuEntryPoint>()
                .WithParameter(menuMusic);
    }
}
