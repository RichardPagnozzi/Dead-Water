using System;

namespace DeadWater.Core.StateMachine
{
    /// <summary>
    /// Synchronous state transitions. The owner supplies state instances and drives Update.
    /// Transitions are allowed during Update, but not during Enter or Exit.
    /// </summary>
    public sealed class StateMachine<TState> : IDisposable where TState : class, IState
    {
        private bool _transitioning;
        private bool _disposed;

        public TState Current { get; private set; }

        public void Update(float deltaTime)
        {
            EnsureReady();
            Current?.Update(deltaTime);
        }

        /// <summary>Reusing the current instance is a no-op. Failed transitions leave the machine idle.</summary>
        public void ChangeState(TState next)
        {
            EnsureReady();
            if (next == null) throw new ArgumentNullException(nameof(next));
            if (ReferenceEquals(Current, next)) return;

            _transitioning = true;
            try
            {
                ExitCurrent();
                next.Enter();
                Current = next;
            }
            finally
            {
                _transitioning = false;
            }
        }

        public void Dispose()
        {
            if (_disposed) return;
            EnsureReady();
            _disposed = true;
            ExitCurrent();
        }

        private void ExitCurrent()
        {
            var previous = Current;
            Current = null;
            previous?.Exit();
        }

        private void EnsureReady()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(StateMachine<TState>));
            if (_transitioning)
                throw new InvalidOperationException("Cannot drive the state machine during Enter or Exit.");
        }
    }
}
