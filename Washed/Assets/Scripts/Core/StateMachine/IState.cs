namespace DeadWater.Core.StateMachine
{
    public interface IState
    {
        // Prepare the state before its first update.
        void Enter();

        // Advance the active state by the elapsed time in seconds.
        void Update(float deltaTime);

        // Release resources owned by the outgoing state.
        void Exit();
    }
}
