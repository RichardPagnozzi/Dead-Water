using System;

namespace DeadWater.Core.Events
{
    // Dispatch events on the main thread in registration order.
    public interface IEventManager
    {
        // Register a callback for the exact message type.
        void AddListener<T>(Action<T> handler);

        // Remove the most recent matching callback, if present.
        void RemoveListener<T>(Action<T> handler);

        // Call listeners synchronously in order, stopping on the first exception.
        void Invoke<T>(T message);
    }
}
