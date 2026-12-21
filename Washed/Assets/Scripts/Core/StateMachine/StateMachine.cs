using System;

namespace DeadWater.Core.StateMachine
{
    // Allow transitions during Update or between callbacks, never during Enter or Exit.
    public sealed class StateMachine<TState> : IDisposable where TState : class, IState
    {
        private bool _transitioning;
        private bool _disposed;

        public TState Current { get; private set; }

        // Advance the current state, if one has been entered.
        public void Update(float deltaTime)
        {
            EnsureStateMachineReady();
            Current?.Update(deltaTime);
        }

        // Ignore the active instance and leave the machine idle if a transition fails.
        public void ChangeState(TState next)
        {
            EnsureStateMachineReady();
            if (next == null)
            {
                throw new ArgumentNullException(nameof(next));
            }

            if (ReferenceEquals(Current, next))
            {
                return;
            }

            _transitioning = true;
            try
            {
                ExitCurrentState();
                next.Enter();
                Current = next;
            }
            finally
            {
                _transitioning = false;
            }
        }

        // Exit the active state once and prevent further use.
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            EnsureStateMachineReady();
            _disposed = true;
            ExitCurrentState();
        }

        // Clear the active state before running its exit callback.
        private void ExitCurrentState()
        {
            var previous = Current;
            Current = null;
            previous?.Exit();
        }

        // Reject operations after disposal or during entry and exit callbacks.
        private void EnsureStateMachineReady()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(StateMachine<TState>));
            }

            if (_transitioning)
            {
                throw new InvalidOperationException("Cannot drive the state machine during Enter or Exit.");
            }
        }
    }
}
