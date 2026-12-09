using System.Collections.Generic;
using VContainer.Unity;

public class GameBootstrapper : IStartable
{
    private readonly StateMachine stateMachine;
    private readonly IReadOnlyList<IExitableState> states;

    // VContainer сам соберёт все зарегистрированные Состояния в список
    public GameBootstrapper(StateMachine _stateMachine, IReadOnlyList<IExitableState> _states)
    {
        stateMachine = _stateMachine;
        states = _states;
    }

    public void Start()
    {
        foreach (var _state in states)
        {
            stateMachine.AddState(_state);
        }

        // 2. Запускаем стартовое состояние игры
        stateMachine.Enter<MainMenuState>();
    }
}
