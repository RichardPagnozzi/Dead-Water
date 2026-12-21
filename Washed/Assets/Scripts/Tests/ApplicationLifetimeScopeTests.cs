using System.Collections;
using DeadWater.Application;
using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
using DeadWater.Core.Events;
using DeadWater.Gameplay.Data;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VContainer;

namespace DeadWater.Tests
{
    public sealed class ApplicationLifetimeScopeTests
    {
        // Verify that scene changes and child disposal preserve the shared services.
        [UnityTest]
        public IEnumerator ApplicationRootSurvivesSceneChangesAndChildDisposal()
        {
            yield return new EnterPlayMode();

            var root = GetSingleApplicationRoot();
            Assert.That(root.Container, Is.Not.Null);
            Assert.That(root.gameObject.scene, Is.Not.EqualTo(SceneManager.GetActiveScene()));

            var child = root.CreateChild();
            Assert.AreSame(root.Container.Resolve<ISaveService>(), child.Container.Resolve<ISaveService>());
            var database = root.Container.Resolve<IGameDatabase>();
            Assert.That(child.Container.Resolve<IGameDatabase>(), Is.SameAs(database));
            var events = root.Container.Resolve<IEventManager>();
            Assert.That(child.Container.Resolve<IEventManager>(), Is.SameAs(events));
            Assert.That(child.Container.Resolve<ApplicationLifetimeScope>(), Is.SameAs(root));
            child.Dispose();
            Assert.DoesNotThrow(() => events.Invoke(42));

            var scene = SceneManager.CreateScene("BootstrapTest");
            yield return SceneManager.UnloadSceneAsync(scene);
            Assert.That(GetSingleApplicationRoot(), Is.SameAs(root));
            Assert.That(root.Container.Resolve<ApplicationLifetimeScope>(), Is.SameAs(root));
            yield return new ExitPlayMode();
        }

        // Verify that sandbox services cannot overwrite the application's active profile.
        [UnityTest]
        public IEnumerator SandboxUsesAnIsolatedProfile()
        {
            yield return new EnterPlayMode();
            var root = GetSingleApplicationRoot();
            var production = root.Container.Resolve<ISaveService>();
            var originalProfile = production.CurrentProfile;
            var sandbox = root.CreateChild<SandboxScope>();
            var temporary = sandbox.Container.Resolve<ISaveService>();
            Assert.AreNotSame(production, temporary);
            Assert.AreNotEqual(ApplicationLifetimeScope.SaveDirectory, sandbox.SaveDirectory);
            Assert.IsNotNull(temporary.CurrentProfile);
            Assert.AreNotSame(originalProfile, temporary.CurrentProfile);
            Assert.AreSame(originalProfile, production.CurrentProfile);
            sandbox.Dispose();
            yield return new ExitPlayMode();
        }

        // Require exactly one live application root.
        private static ApplicationLifetimeScope GetSingleApplicationRoot()
        {
            var roots = Object.FindObjectsByType<ApplicationLifetimeScope>();
            Assert.That(roots, Has.Length.EqualTo(1));
            return roots[0];
        }
    }
}
