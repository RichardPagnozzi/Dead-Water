using System;
using System.Threading.Tasks;
using DeadWater.Application.Scenes;
using DeadWater.Core.Events;
using NUnit.Framework;

namespace DeadWater.Tests
{
    public sealed class SceneServiceTests
    {
        private sealed class TestSceneLoader : ISceneLoader
        {
            public SceneId? ActiveScene { get; private set; } = SceneId.MainMenu;
            public TaskCompletionSource<bool> PendingLoad { get; } = new();

            // Hold activation halfway through loading until the test supplies an outcome.
            public async Task LoadSceneAsync(SceneId destination, Action<float> reportProgress)
            {
                reportProgress(0.5f);
                await PendingLoad.Task;
                ActiveScene = destination;
            }
        }

        // Verify progress and event timing without loading a Unity scene.
        [Test]
        public async Task TransitionEventsSurroundSceneActivation()
        {
            using var events = new EventManager();
            var loader = new TestSceneLoader();
            var scenes = new SceneService(loader, events);
            var trace = "";
            events.AddListener<SceneLoadStarted>(message =>
            {
                Assert.IsTrue(scenes.IsLoading);
                Assert.AreEqual(SceneId.Harbor, message.Destination);
                trace += "start";
            });
            events.AddListener<SceneLoadCompleted>(message =>
            {
                Assert.IsFalse(scenes.IsLoading);
                Assert.AreEqual(message.Destination, scenes.CurrentScene);
                trace += "complete";
            });

            var transition = scenes.LoadSceneAsync(SceneId.Harbor);
            Assert.AreEqual("start", trace);
            Assert.AreEqual(0.5f, scenes.LoadProgress);
            Assert.AreEqual(SceneId.MainMenu, scenes.CurrentScene);
            var overlap = scenes.LoadSceneAsync(SceneId.Expedition);
            Assert.IsInstanceOf<InvalidOperationException>(overlap.Exception?.InnerException);
            loader.PendingLoad.SetResult(true);
            await transition;
            Assert.AreEqual("startcomplete", trace);
            Assert.AreEqual(1f, scenes.LoadProgress);
        }

        // Reject unknown IDs and leave an already active scene intact.
        [Test]
        public void InvalidAndRedundantRequestsDoNotStartLoads()
        {
            using var events = new EventManager();
            var scenes = new SceneService(new TestSceneLoader(), events);
            events.AddListener<SceneLoadStarted>(_ => Assert.Fail());
            scenes.LoadSceneAsync(SceneId.MainMenu).GetAwaiter().GetResult();
            var invalid = scenes.LoadSceneAsync((SceneId)999);
            Assert.IsInstanceOf<ArgumentOutOfRangeException>(invalid.Exception?.InnerException);
            Assert.IsFalse(scenes.IsLoading);
        }

        // Report load failures and release the lock for a subsequent request.
        [Test]
        public void FailedLoadsReleaseTheTransitionLock()
        {
            using var events = new EventManager();
            var loader = new TestSceneLoader();
            var scenes = new SceneService(loader, events);
            var failure = new InvalidOperationException("Simulated load failure");
            loader.PendingLoad.SetException(failure);
            int failures = 0;
            events.AddListener<SceneLoadFailed>(message =>
            {
                Assert.AreSame(failure, message.Error);
                failures++;
            });

            Assert.AreSame(failure, scenes.LoadSceneAsync(SceneId.Expedition).Exception?.InnerException);
            Assert.IsFalse(scenes.IsLoading);
            Assert.AreEqual(0f, scenes.LoadProgress);
            Assert.AreSame(failure, scenes.LoadSceneAsync(SceneId.Harbor).Exception?.InnerException);
            Assert.AreEqual(2, failures);
        }
    }
}
