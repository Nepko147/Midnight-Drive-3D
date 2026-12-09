using System;
using System.Collections.Generic;
using VContainer.Unity;

public class StateMachine : ITickable
{
    private readonly Dictionary<Type, IExitableState> states = new();
    private IExitableState activeState;
    private Action tickAction;

    // Регистрация состояний при инициализации
    public void AddState(IExitableState _state)
    {
        states[_state.GetType()] = _state;
    }

    // Переход в обычное состояние без параметров
    public void Enter<TState>() where TState : class, IState
    {
        TState _newState = ChangeState<TState>();
        _newState.Enter();
        tickAction = _newState.Tick;
    }

    // Переход в состояние с передачей данных (Payload)
    public void Enter<TState, TPayload>(TPayload _payload) where TState : class, IPayloadedState<TPayload>
    {
        TState _newState = ChangeState<TState>();
        _newState.Enter(_payload);
        tickAction = _newState.Tick;
    }

    // Вызывается каждый кадр (через VContainer ITickable или вручную из Update объекта).
    // Нопример при помощи вызова localStateMachine.Tick() внутри Update.
    // Нужно, если машина состояний используется локально внутри какого-то объекта
    public void Tick()
    {
        tickAction?.Invoke();
    }

    private TState ChangeState<TState>() where TState : class, IExitableState
    {
        activeState?.Exit();

        TState _state = states[typeof(TState)] as TState;
        activeState = _state;

        return _state;
    }
}
