using System;

namespace DeadWater.Core.Events
{
    /// <summary>Main-thread, synchronous notifications keyed by the exact message type.</summary>
    public interface IEventBus
    {
        /// <summary>Dispose the returned subscription when its owner leaves scope.</summary>
        IDisposable Subscribe<T>(Action<T> handler);

        /// <summary>
        /// Calls listeners in registration order. Additions wait until the next publish.
        /// Disposed listeners are skipped. A handler exception stops dispatch and propagates.
        /// </summary>
        void Publish<T>(T message);
    }
}
