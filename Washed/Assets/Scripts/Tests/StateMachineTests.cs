using System;
using DeadWater.Core.StateMachine;
using NUnit.Framework;

namespace DeadWater.Tests
{
    public sealed class StateMachineTests
    {
        private sealed class State : IState
        {
            public Action OnEnter;
            public Action<float> OnUpdate;
            public Action OnExit;

            public void Enter() => OnEnter?.Invoke();
            public void Update(float deltaTime) => OnUpdate?.Invoke(deltaTime);
            public void Exit() => OnExit?.Invoke();
        }

        [Test]
        public void RunsCallbacksInOrderAndExitsOnce()
        {
            var machine = new StateMachine<IState>();
            var trace = "";
            var first = new State
            {
                OnEnter = () => trace += "A",
                OnUpdate = dt => { Assert.AreEqual(0.5f, dt); trace += "U"; },
                OnExit = () => trace += "a"
            };
            machine.Update(1);
            machine.ChangeState(first);
            machine.ChangeState(first);
            machine.Update(0.5f);
            machine.ChangeState(new State { OnEnter = () => trace += "B", OnExit = () => trace += "b" });
            machine.Dispose();
            machine.Dispose();
            Assert.AreEqual("AUaBb", trace);
            Assert.IsNull(machine.Current);
            Assert.Throws<ObjectDisposedException>(() => machine.Update(1));
            Assert.Throws<ObjectDisposedException>(() => machine.ChangeState(first));
        }

        [Test]
        public void RejectsNullWithoutExiting()
        {
            using var machine = new StateMachine<IState>();
            var first = new State();
            machine.ChangeState(first);
            Assert.Throws<ArgumentNullException>(() => machine.ChangeState(null));
            Assert.AreSame(first, machine.Current);
        }

        [Test]
        public void TransitionDuringUpdateDoesNotUpdateNewStateUntilNextFrame()
        {
            using var machine = new StateMachine<IState>();
            var updates = 0;
            var next = new State { OnUpdate = _ => updates++ };
            machine.ChangeState(new State { OnUpdate = _ => machine.ChangeState(next) });
            machine.Update(1);
            Assert.AreSame(next, machine.Current);
            Assert.AreEqual(0, updates);
            machine.Update(1);
            Assert.AreEqual(1, updates);
        }

        [Test]
        public void NestedTransitionsAreRejectedAndMachineCanRecover()
        {
            using var machine = new StateMachine<IState>();
            var target = new State();
            Action nested = () => machine.ChangeState(target);
            Assert.Throws<InvalidOperationException>(() => machine.ChangeState(new State { OnEnter = nested }));
            Assert.IsNull(machine.Current);
            machine.ChangeState(new State { OnExit = nested });
            Assert.Throws<InvalidOperationException>(() => machine.ChangeState(target));
            Assert.IsNull(machine.Current);
            machine.ChangeState(target);
            Assert.AreSame(target, machine.Current);
        }
    }
}
