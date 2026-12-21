using System;
using System.Collections.Generic;

namespace DeadWater.Core.Events
{
    public sealed class EventManager : IEventManager, IDisposable
    {
        private readonly Dictionary<Type, object> _listeners = new();
        private bool _disposed;

        // Append a separate registration even if the same callback is already listening.
        public void AddListener<T>(Action<T> handler)
        {
            ThrowIfDisposed();
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            if (!_listeners.TryGetValue(typeof(T), out var entries))
            {
                entries = new List<Listener<T>>();
                _listeners.Add(typeof(T), entries);
            }

            ((List<Listener<T>>)entries).Add(new Listener<T> { Handler = handler });
        }

        // Remove one registration without disturbing an active dispatch.
        public void RemoveListener<T>(Action<T> handler)
        {
            if (handler == null)
            {
                throw new ArgumentNullException(nameof(handler));
            }

            if (!_listeners.TryGetValue(typeof(T), out var entries))
            {
                return;
            }

            var listeners = (List<Listener<T>>)entries;
            for (int i = listeners.Count - 1; i >= 0; i--)
            {
                if (listeners[i].Handler != handler)
                {
                    continue;
                }

                // An invocation already in progress keeps its original list.
                listeners[i].Handler = null;
                if (listeners.Count == 1)
                {
                    _listeners.Remove(typeof(T));
                }
                else
                {
                    var remaining = new List<Listener<T>>(listeners);
                    remaining.RemoveAt(i);
                    _listeners[typeof(T)] = remaining;
                }

                return;
            }
        }

        // Skip removed callbacks and defer new ones until the next invocation.
        public void Invoke<T>(T message)
        {
            ThrowIfDisposed();
            if (!_listeners.TryGetValue(typeof(T), out var entries))
            {
                return;
            }

            var listeners = (List<Listener<T>>)entries;
            int count = listeners.Count;
            for (int i = 0; i < count && !_disposed; i++)
            {
                listeners[i].Handler?.Invoke(message);
            }
        }

        // Stop active dispatches and release all listener references.
        public void Dispose()
        {
            _disposed = true;
            _listeners.Clear();
        }

        // Reject new listeners and invocations after shutdown.
        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                throw new ObjectDisposedException(nameof(EventManager));
            }
        }

        private sealed class Listener<T>
        {
            public Action<T> Handler;
        }
    }
}
