using System;
using DeadWater.Core.Events;
using NUnit.Framework;

namespace DeadWater.Tests
{
    public sealed class EventBusTests
    {
        [Test]
        public void DispatchesOnlyExactTypesInOrder()
        {
            using var bus = new EventBus();
            var trace = "";
            bus.Subscribe<object>(_ => Assert.Fail());
            bus.Subscribe<int>(value => trace += value);
            bus.Subscribe<int>(_ => trace += "B");
            bus.Publish("ignored");
            bus.Publish(1);
            Assert.AreEqual("1B", trace);
        }

        [Test]
        public void DuplicateCallbacksHaveIndependentTokens()
        {
            using var bus = new EventBus();
            var count = 0;
            Action<int> increment = _ => count++;
            var first = bus.Subscribe(increment);
            var second = bus.Subscribe(increment);
            first.Dispose();
            first.Dispose();
            bus.Publish(1);
            second.Dispose();
            bus.Publish(2);
            Assert.AreEqual(1, count);
        }

        [Test]
        public void ChangesDuringDispatchApplyToNestedPublishes()
        {
            using var bus = new EventBus();
            var trace = "";
            IDisposable next = null;
            bus.Subscribe<int>(value =>
            {
                trace += value;
                if (value != 1) return;
                next.Dispose();
                bus.Subscribe<int>(n => trace += "B" + n);
                bus.Publish(2);
            });
            next = bus.Subscribe<int>(_ => Assert.Fail());
            bus.Publish(1);
            Assert.AreEqual("12B2", trace);
        }

        [Test]
        public void DisposalStopsDispatchAndRejectsFurtherUse()
        {
            var bus = new EventBus();
            bus.Subscribe<int>(_ => bus.Dispose());
            var token = bus.Subscribe<int>(_ => Assert.Fail());
            bus.Publish(1);
            token.Dispose();
            bus.Dispose();
            Assert.Throws<ObjectDisposedException>(() => bus.Publish(1));
            Assert.Throws<ObjectDisposedException>(() => bus.Subscribe<int>(_ => { }));
        }

        [Test]
        public void InvalidHandlersAndListenerFailuresAreVisible()
        {
            using var bus = new EventBus();
            Assert.Throws<ArgumentNullException>(() => bus.Subscribe<int>(null));
            bus.Subscribe<int>(_ => throw new InvalidOperationException());
            bus.Subscribe<int>(_ => Assert.Fail());
            Assert.Throws<InvalidOperationException>(() => bus.Publish(1));
        }
    }
}
