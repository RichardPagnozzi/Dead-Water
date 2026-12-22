using System;
using System.IO;
using System.Threading.Tasks;
using DeadWater.Application;
using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
using DeadWater.Gameplay.Expeditions;
using NUnit.Framework;

namespace DeadWater.Tests
{
    public sealed class GameFlowTests
    {
        private sealed class TestScenes : ISceneService
        {
            public SceneId? CurrentScene { get; set; } = SceneId.MainMenu;
            public bool IsLoading { get; set; }
            public float LoadProgress => 0f;
            public bool FailNextLoad { get; set; }

            // Simulate a scene switch or one failed request without starting Unity.
            public Task LoadSceneAsync(SceneId destination)
            {
                if (FailNextLoad)
                {
                    FailNextLoad = false;
                    return Task.FromException(new InvalidOperationException("Scene unavailable."));
                }

                CurrentScene = destination;
                return Task.CompletedTask;
            }
        }

        private string _directory;
        private TestScenes _scenes;
        private SaveService _saves;
        private GameFlow _flow;

        // Verify that only a confirmed restart replaces progress and leaves preferences intact.
        [Test]
        public async Task RestartReplacesProfileAndKeepsSettings()
        {
            _saves.CreateProfile(new PlayerProfile { Experience = 42 });
            _saves.SaveSettings(new GameSettings { MusicVolume = 0.25f });
            Assert.Throws<InvalidOperationException>(() => _saves.CreateProfile());
            await _flow.RestartGameAsync();
            Assert.AreEqual(SceneId.Harbor, _scenes.CurrentScene);
            Assert.AreEqual(0, _saves.LoadProfile().Experience);
            Assert.AreEqual(0.25f, _saves.LoadSettings().MusicVolume);
        }

        // Use real persistence in a unique test directory for every run.
        [SetUp]
        public void CreateTestGame()
        {
            _directory = Path.GetFullPath(Path.Combine("Temp", $"GameFlow-{Guid.NewGuid():N}"));
            _scenes = new TestScenes();
            _saves = new SaveService(_directory);
            _flow = new GameFlow(_scenes, _saves);
        }

        // Remove only files in the isolated test directory.
        [TearDown]
        public void RemoveTestGame()
        {
            if (!Directory.Exists(_directory))
            {
                return;
            }

            foreach (string file in Directory.GetFiles(_directory))
            {
                File.Delete(file);
            }

            Directory.Delete(_directory);
        }

        // Carry permanent progress through extraction, victory and a profile reload.
        [Test]
        public async Task SuccessfulExpeditionsBankCargoAndRestoreProgress()
        {
            await _flow.StartNewGameAsync();
            var loadout = new[] { "harpoon" };
            var settings = new ExpeditionSettings("reef", "dinghy", loadout, "standard");
            await _flow.StartExpeditionAsync(settings);
            loadout[0] = "cannon";
            var session = _flow.CurrentExpedition;
            Assert.AreEqual("harpoon", session.Settings.LoadoutIds[0]);
            session.CurrentWave = 5;
            session.ExperienceEarned = 40;
            session.AddCargo("salvage", 3);
            Assert.IsEmpty(_saves.CurrentProfile.StoredCargo);
            await _flow.EndExpeditionAsync(ExpeditionOutcome.Extracted);
            Assert.IsNull(_flow.CurrentExpedition);
            Assert.AreEqual(SceneId.Harbor, _scenes.CurrentScene);

            await _flow.StartExpeditionAsync(settings);
            Assert.IsEmpty(_flow.CurrentExpedition.Cargo);
            _flow.CurrentExpedition.AddCargo("salvage");
            await _flow.EndExpeditionAsync(ExpeditionOutcome.Victory);
            _saves.CurrentProfile.Money = 10;
            await _flow.ReturnToMainMenuAsync();
            _saves.CloseProfile();
            await _flow.ContinueGameAsync();
            Assert.AreEqual(4, _saves.CurrentProfile.StoredCargo["salvage"]);
            Assert.AreEqual(40, _saves.CurrentProfile.Experience);
            Assert.AreEqual(10, _saves.CurrentProfile.Money);
            Assert.AreEqual(5, _saves.CurrentProfile.Statistics.HighestWave);
        }

        // Defeat loses only the current cargo while retaining XP and lifetime records.
        [Test]
        public async Task DefeatPreservesExperienceAndPreviousCargo()
        {
            await _flow.StartNewGameAsync();
            _saves.CurrentProfile.StoredCargo.Add("fish", 2);
            await _flow.StartExpeditionAsync(new ExpeditionSettings());
            var session = _flow.CurrentExpedition;
            session.AddCargo("fish", 5);
            session.ExperienceEarned = 15;
            session.FishCaught = 5;
            session.EnemiesKilled = 3;
            await _flow.EndExpeditionAsync(ExpeditionOutcome.Defeat);
            var profile = _saves.LoadProfile();
            Assert.AreEqual(2, profile.StoredCargo["fish"]);
            Assert.AreEqual(15, profile.Experience);
            Assert.AreEqual(5, profile.Statistics.FishCaught);
            Assert.AreEqual(3, profile.Statistics.EnemiesDefeated);
        }

        // Retry a failed return without repeating the checkpoint.
        [Test]
        public async Task FailedReturnCannotAwardTheSameRunTwice()
        {
            await _flow.StartNewGameAsync();
            await _flow.StartExpeditionAsync(new ExpeditionSettings());
            _flow.CurrentExpedition.ExperienceEarned = 25;
            _scenes.FailNextLoad = true;
            var failed = _flow.EndExpeditionAsync(ExpeditionOutcome.Extracted);
            Assert.IsTrue(failed.IsFaulted);
            Assert.IsInstanceOf<InvalidOperationException>(failed.Exception.InnerException);
            await _flow.EndExpeditionAsync(ExpeditionOutcome.Extracted);
            Assert.AreEqual(25, _saves.LoadProfile().Experience);
        }

        // Restore live profile values and keep the run available after a failed write.
        [Test]
        public async Task FailedCheckpointLeavesRewardsPending()
        {
            await _flow.StartNewGameAsync();
            await _flow.StartExpeditionAsync(new ExpeditionSettings());
            _flow.CurrentExpedition.AddCargo("fish");
            _flow.CurrentExpedition.ExperienceEarned = 12;
            string path = Path.Combine(_directory, SaveService.ProfileFileName);
            string original = File.ReadAllText(path);
            File.WriteAllText(path, "broken");
            Assert.Throws<InvalidDataException>(() => _flow.EndExpeditionAsync(ExpeditionOutcome.Extracted)
                .GetAwaiter().GetResult());
            Assert.AreEqual(0, _saves.CurrentProfile.Experience);
            Assert.IsEmpty(_saves.CurrentProfile.StoredCargo);
            Assert.AreEqual(SceneId.Expedition, _scenes.CurrentScene);
            File.WriteAllText(path, original);
            await _flow.EndExpeditionAsync(ExpeditionOutcome.Extracted);
            Assert.AreEqual(12, _saves.LoadProfile().Experience);
        }

        // A failed departure must leave no stale session behind.
        [Test]
        public async Task FailedDepartureClearsTheSession()
        {
            await _flow.StartNewGameAsync();
            _scenes.FailNextLoad = true;
            var failed = _flow.StartExpeditionAsync(new ExpeditionSettings());
            Assert.IsInstanceOf<InvalidOperationException>(failed.Exception?.InnerException);
            Assert.IsNull(_flow.CurrentExpedition);
            _scenes.IsLoading = true;
            var blocked = _flow.StartExpeditionAsync(new ExpeditionSettings());
            Assert.IsInstanceOf<InvalidOperationException>(blocked.Exception?.InnerException);
            Assert.IsNull(_flow.CurrentExpedition);
        }

        // Entering either gameplay scene directly must leave player storage untouched.
        [Test]
        public async Task ScenePreviewsDoNotCreateProfiles()
        {
            _scenes.CurrentScene = SceneId.Expedition;
            await _flow.EndExpeditionAsync(ExpeditionOutcome.Extracted);
            await _flow.StartExpeditionAsync(new ExpeditionSettings());
            _flow.CurrentExpedition.ExperienceEarned = 10;
            await _flow.EndExpeditionAsync(ExpeditionOutcome.Victory);
            Assert.IsFalse(_saves.ProfileExists());
        }
    }
}
