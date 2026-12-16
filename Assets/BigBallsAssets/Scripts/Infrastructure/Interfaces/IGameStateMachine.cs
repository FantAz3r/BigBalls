namespace BigBalls.Infrastructure.DI
{
    public interface IGameStateMachine
    {
        void EnterIn<TState, TPayload>(TPayload levelID, bool autoStart = false) where TState : class, IPayloadedState<TPayload>;
        void EnterIn<TState>() where TState : class, IState;
    }
}