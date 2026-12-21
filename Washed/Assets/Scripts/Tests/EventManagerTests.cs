using System;
using DeadWater.Core.Events;
using NUnit.Framework;

namespace DeadWater.Tests
{
    public sealed class EventManagerTests
    {
        // Verify that only exact type matches run, in registration order.
        [Test]
        public void DispatchesOnlyExactTypesInOrder()
        {
            using var events = new EventManager();
            var trace = "";
            events.AddListener<object>(_ => Assert.Fail());
            events.AddListener<int>(value => trace += value);
            events.AddListener<int>(_ => trace += "B");
            events.Invoke("ignored");
            events.Invoke(1);
            Assert.AreEqual("1B", trace);
        }

        // Check that each removal cancels only one matching registration.
        [Test]
        public void DuplicateListenersAreRemovedOneAtATime()
        {
            using var events = new EventManager();
            var count = 0;
            Action<int> increment = _ => count++;
            events.AddListener(increment);
            events.AddListener(increment);
            events.RemoveListener(increment);
            events.Invoke(1);
            events.RemoveListener(increment);
            events.Invoke(2);
            Assert.AreEqual(1, count);
        }

        // Verify that nested calls see additions and skip removed listeners.
        [Test]
        public void ChangesDuringDispatchApplyToNestedInvocations()
        {
            using var events = new EventManager();
            var trace = "";
            Action<int> next = _ => Assert.Fail();
            events.AddListener<int>(value =>
            {
                trace += value;
                if (value != 1)
                {
                    return;
                }

                events.RemoveListener(next);
                events.AddListener<int>(n => trace += "B" + n);
                events.Invoke(2);
            });
            events.AddListener(next);
            events.Invoke(1);
            Assert.AreEqual("12B2", trace);
        }

        // Check that disposal interrupts callbacks and prevents reuse.
        [Test]
        public void DisposalStopsDispatchAndRejectsFurtherUse()
        {
            var events = new EventManager();
            events.AddListener<int>(_ => events.Dispose());
            Action<int> listener = _ => Assert.Fail();
            events.AddListener(listener);
            events.Invoke(1);
            events.RemoveListener(listener);
            events.Dispose();
            Assert.Throws<ObjectDisposedException>(() => events.Invoke(1));
            Assert.Throws<ObjectDisposedException>(() => events.AddListener<int>(_ => { }));
        }

        // Ensure null callbacks and listener exceptions reach the caller.
        [Test]
        public void InvalidHandlersAndListenerFailuresAreVisible()
        {
            using var events = new EventManager();
            Assert.Throws<ArgumentNullException>(() => events.AddListener<int>(null));
            events.AddListener<int>(_ => throw new InvalidOperationException());
            events.AddListener<int>(_ => Assert.Fail());
            Assert.Throws<InvalidOperationException>(() => events.Invoke(1));
        }
    }
}
