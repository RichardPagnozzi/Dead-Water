using System;
using System.Collections.Generic;

namespace DeadWater.Core.Events
{
    public sealed class EventBus : IEventBus, IDisposable
    {
        private readonly Dictionary<Type, Delegate> _listeners = new Dictionary<Type, Delegate>();
        private bool _disposed;

        public IDisposable Subscribe<T>(Action<T> handler)
        {
            ThrowIfDisposed();
            if (handler == null) throw new ArgumentNullException(nameof(handler));

            var subscription = new Subscription<T>(this, handler);
            _listeners.TryGetValue(typeof(T), out var current);
            _listeners[typeof(T)] = (Action<T>)current + subscription.Invoke;
            return subscription;
        }

        public void Publish<T>(T message)
        {
            ThrowIfDisposed();
            // Multicast delegates are immutable, so dispatch needs no snapshot allocation.
            if (_listeners.TryGetValue(typeof(T), out var current))
                ((Action<T>)current)(message);
        }

        public void Dispose()
        {
            _disposed = true;
            _listeners.Clear();
        }

        private void ThrowIfDisposed()
        {
            if (_disposed) throw new ObjectDisposedException(nameof(EventBus));
        }

        // A distinct target lets callers independently remove identical callbacks.
        private sealed class Subscription<T> : IDisposable
        {
            private EventBus _owner;
            private Action<T> _handler;

            public Subscription(EventBus owner, Action<T> handler)
            {
                _owner = owner;
                _handler = handler;
            }

            public void Invoke(T message)
            {
                if (_owner != null && !_owner._disposed)
                    _handler(message);
            }

            public void Dispose()
            {
                if (_owner == null) return;
                var listeners = _owner._listeners;
                _owner = null;
                _handler = null;

                if (!listeners.TryGetValue(typeof(T), out var current)) return;
                var remaining = (Action<T>)current - Invoke;
                if (remaining == null) listeners.Remove(typeof(T));
                else listeners[typeof(T)] = remaining;
            }
        }
    }
}
