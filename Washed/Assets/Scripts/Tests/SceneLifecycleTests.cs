using System.Collections;
using DeadWater.Application;
using DeadWater.Application.Scenes;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using VContainer;

namespace DeadWater.Tests
{
    public sealed class SceneLifecycleTests
    {
        // Verify that each transition replaces the scene scope and retains the application service.
        [UnityTest]
        public IEnumerator ProductionScenesShareOnePersistentRoot()
        {
            yield return new EnterPlayMode();
            var root = Object.FindAnyObjectByType<ApplicationLifetimeScope>();
            var scenes = root.Container.Resolve<ISceneService>();
            var document = root.GetComponentInChildren<UIDocument>();
            Assert.IsNotNull(document);
            var route = new[] { SceneId.MainMenu, SceneId.Harbor, SceneId.Expedition, SceneId.MainMenu };
            foreach (var destination in route)
            {
                var previous = Object.FindAnyObjectByType<SceneScope>();
                bool changesScene = scenes.CurrentScene != destination;
                var transition = scenes.LoadSceneAsync(destination);
                double deadline = Time.realtimeSinceStartupAsDouble + 30;
                while (!transition.IsCompleted)
                {
                    Assert.Less(Time.realtimeSinceStartupAsDouble, deadline, $"Timed out loading {destination}.");
                    yield return null;
                }

                transition.GetAwaiter().GetResult();

                Assert.AreEqual(destination, scenes.CurrentScene);
                var scopes = Object.FindObjectsByType<SceneScope>();
                Assert.AreEqual(1, scopes.Length);
                Assert.AreSame(root, scopes[0].Parent);
                Assert.AreSame(scenes, scopes[0].Container.Resolve<ISceneService>());
                string layout = destination == SceneId.Expedition ? "ExpeditionHUD" : destination.ToString();
                var ui = document.rootVisualElement;
                Assert.IsNotNull(ui.Q<TemplateContainer>(layout));
                Assert.AreEqual(1, ui.Q("Hud").childCount + ui.Q("Screen").childCount);
                Assert.AreEqual(DisplayStyle.None, ui.Q("Loading").style.display.value);
                if (changesScene)
                {
                    Assert.IsTrue(previous == null);
                }
            }

            yield return new ExitPlayMode();
        }
    }
}
