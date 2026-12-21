using System;

namespace DeadWater.Core.Events
{
    /// <summary>Main-thread, synchronous notifications keyed by the exact message type.</summary>
    public interface IEventManager
    {
        void AddListener<T>(Action<T> handler);

        /// <summary>Removes the most recent matching registration, if present.</summary>
        void RemoveListener<T>(Action<T> handler);

        /// <summary>
        /// Calls listeners in order, skipping removed listeners. New listeners wait for
        /// the next invocation. An exception stops dispatch and propagates to the caller.
        /// </summary>
        void Invoke<T>(T message);
    }
}
