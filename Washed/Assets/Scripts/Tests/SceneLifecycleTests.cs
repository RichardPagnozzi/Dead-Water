using System.Collections;
using DeadWater.Application;
using DeadWater.Application.Audio;
using DeadWater.Application.Input;
using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
using DeadWater.Application.UI;
using DeadWater.Gameplay.Expeditions;
using DeadWater.Presentation.UI;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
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
            var flow = root.Container.Resolve<GameFlow>();
            var document = root.GetComponentInChildren<UIDocument>();
            Assert.IsNotNull(document);
            var route = new[] { SceneId.MainMenu, SceneId.Harbor, SceneId.Expedition, SceneId.Harbor, SceneId.MainMenu };
            foreach (var destination in route)
            {
                var previous = Object.FindAnyObjectByType<SceneScope>();
                bool changesScene = scenes.CurrentScene != destination;
                if (destination == SceneId.Expedition)
                {
                    // Never commit rewards to a profile opened by a live editor tool.
                    Assert.IsNull(root.Container.Resolve<ISaveService>().CurrentProfile,
                        "Close the profile editor before running the scene preview test.");
                }

                var transition = destination switch
                {
                    SceneId.Expedition => flow.StartExpeditionAsync(new ExpeditionSettings()),
                    SceneId.Harbor when flow.CurrentExpedition != null =>
                        flow.EndExpeditionAsync(ExpeditionOutcome.Extracted),
                    _ => scenes.LoadSceneAsync(destination)
                };
                if (!transition.IsCompleted)
                {
                    Assert.IsFalse(InputSystem.actions.FindActionMap("Player", true).enabled);
                }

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
                if (destination == SceneId.Expedition)
                {
                    Assert.AreSame(flow.CurrentExpedition, scopes[0].Container.Resolve<ExpeditionSession>());
                }
                else
                {
                    Assert.IsNull(flow.CurrentExpedition);
                }
                VerifySceneInput(scopes[0], destination);
                Assert.AreSame(root.Container.Resolve<AudioService>(), scopes[0].Container.Resolve<AudioService>());
                string layout = destination == SceneId.Expedition ? "ExpeditionHUD" : destination.ToString();
                var screen = scopes[0].GetComponentInChildren<UIDocument>();
                Assert.IsNotNull(screen);
                Assert.AreEqual(layout, screen.visualTreeAsset.name);
                Assert.AreSame(document.panelSettings, screen.panelSettings);
                Assert.AreEqual(DisplayStyle.None, document.rootVisualElement.style.display.value);
                if (destination == SceneId.MainMenu)
                {
                    VerifyMenuNavigation(scopes[0], screen);
                }
                if (changesScene)
                {
                    Assert.IsTrue(previous == null);
                }
            }

            yield return new ExitPlayMode();
        }

        // Check duplicate prevention, prefab injection, modal priority and screen restoration.
        private static void VerifyMenuNavigation(SceneScope scope, UIDocument menu)
        {
            var manager = scope.Container.Resolve<UIManager>();
            Assert.IsNotNull(menu.GetComponent<MainMenuPresenter>());
            Assert.IsNotNull(menu.GetComponent<MainMenuView>());
            manager.Show("Settings");
            manager.Show("Settings");
            Assert.AreEqual(1, scope.GetComponentsInChildren<SettingsPresenter>().Length);
            Assert.AreEqual(DisplayStyle.None, menu.rootVisualElement.style.display.value);
            var settings = scope.GetComponentInChildren<SettingsView>();
            Assert.IsNotNull(settings);
            var slider = settings.GetComponent<UIDocument>().rootVisualElement.Q<Slider>("music");
            slider.value = 0.37f;
            ConfirmationPresenter.ShowConfirmation(manager, "Test?", "OK", () => { });
            Assert.IsNull(manager.OpenModal("Confirmation"));
            Assert.IsFalse(slider.enabledInHierarchy);
            manager.GoBack();
            Assert.IsTrue(slider.enabledInHierarchy);
            Assert.AreEqual(0.37f, slider.value);
            manager.GoBack();
            manager.GoBack();
            Assert.AreEqual(DisplayStyle.Flex, menu.rootVisualElement.style.display.value);
            Assert.AreEqual(1, scope.GetComponentsInChildren<UIDocument>().Length);
        }

        // Confirm that UI input survives scene changes and dialogs suspend only player actions.
        private static void VerifySceneInput(SceneScope scope, SceneId destination)
        {
            var player = scope.Container.Resolve<GameplayInput>().Player;
            var ui = InputSystem.actions.FindActionMap("UI", true);
            Assert.IsTrue(ui.enabled);
            Assert.AreEqual(destination == SceneId.Expedition, player.enabled);
            if (destination != SceneId.Expedition)
            {
                return;
            }

            ConfirmationPresenter.ShowConfirmation(scope.Container.Resolve<UIManager>(), "Test input?", "OK", () => { });
            Assert.IsFalse(player.enabled);
            Assert.IsTrue(ui.enabled);
            scope.Container.Resolve<UIManager>().GoBack();
            Assert.IsTrue(player.enabled);
        }

        // Exercise both channels with a silent clip without writing settings or importing audio.
        [UnityTest]
        public IEnumerator AudioChannelsApplyMasterAndChannelVolumes()
        {
            yield return new EnterPlayMode();
            var root = Object.FindAnyObjectByType<ApplicationLifetimeScope>();
            var audio = root.Container.Resolve<AudioService>();
            var clip = AudioClip.Create("Silent test", 44100, 1, 44100, false);
            try
            {
                audio.ApplyVolumeSettings(new GameSettings
                {
                    MasterVolume = 0.5f,
                    MusicVolume = 0.4f,
                    EffectsVolume = 0.8f
                });
                audio.PlayMusic(clip);
                audio.PlayEffect(clip);
                var sources = root.GetComponents<AudioSource>();
                var music = System.Array.Find(sources, source => source.loop);
                var effects = System.Array.Find(sources, source => !source.loop);
                Assert.AreSame(clip, music.clip);
                Assert.AreEqual(0.2f, music.volume, 0.001f);
                Assert.AreEqual(0.4f, effects.volume, 0.001f);
                audio.StopMusic();
                Assert.IsNull(music.clip);
            }
            finally
            {
                Object.Destroy(clip);
            }

            yield return new ExitPlayMode();
        }
    }
}
