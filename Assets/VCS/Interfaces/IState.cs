public interface IExitableState
{
    void Exit();
}

public interface IState : IExitableState // Пеоеход
{
    void Enter();
    
    void Tick(); // Аналог Update() из VContainer, но не требующий MonoBehaviour
}

public interface IPayloadedState<TPayload> : IExitableState // Пеоеход с передачей данных
{
    void Enter(TPayload _payload);
    
    void Tick();
}