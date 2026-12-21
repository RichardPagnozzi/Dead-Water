using System;
using System.IO;
using DeadWater.Application.Persistence;
using NUnit.Framework;

namespace DeadWater.Tests
{
    public sealed class SaveServiceTests
    {
        private string _directory;
        private SaveService _saves;
        private string ProfilePath => Path.Combine(_directory, "profile-1.json");
        private string BackupPath => Path.ChangeExtension(ProfilePath, ".bak");

        // Isolate each test from real player files and other test runs.
        [SetUp]
        public void CreateTestStorage()
        {
            _directory = Path.GetFullPath(Path.Combine("Temp", $"SaveTest-{Guid.NewGuid():N}"));
            _saves = new SaveService(_directory);
        }

        // Remove only the files created in this test's unique directory.
        [TearDown]
        public void RemoveTestStorage()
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

        // Load profiles written before cargo was added without resetting permanent progress.
        [Test]
        public void OlderProfilesStartWithEmptyCargo()
        {
            Directory.CreateDirectory(_directory);
            File.WriteAllText(ProfilePath, "{\"Version\":1,\"Data\":{\"Experience\":42,\"Money\":10,\"Boats\":[]," +
                "\"Statistics\":{\"EnemiesDefeated\":1,\"FishCaught\":2,\"HighestWave\":3}}}");
            var profile = _saves.LoadProfile();
            Assert.AreEqual(42, profile.Experience);
            Assert.IsEmpty(profile.StoredCargo);
        }

        // Verify that permanent upgrades, statistics and currency survive a restart.
        [Test]
        public void ProfileProgressRoundTripsAcrossSessions()
        {
            var profile = _saves.CreateProfile();
            profile.Experience = 120;
            profile.Money = 50;
            profile.Statistics.FishCaught = 3;
            profile.Boats.Add(new OwnedBoat { DefinitionId = "dinghy", PurchasedSlots = 2 });
            _saves.SaveCurrentProfile();
            _saves.CloseProfile();

            var loaded = new SaveService(_directory).LoadProfile();
            Assert.AreEqual(120, loaded.Experience);
            Assert.AreEqual(50, loaded.Money);
            Assert.AreEqual(3, loaded.Statistics.FishCaught);
            Assert.AreEqual("dinghy", loaded.Boats[0].DefinitionId);
            Assert.AreEqual(2, loaded.Boats[0].PurchasedSlots);
            Assert.IsEmpty(Directory.GetFiles(_directory, "*.tmp"));
        }

        // Preserve edits made before the first profile save without creating a placeholder file.
        [Test]
        public void FirstManualSavePersistsTheEditedProfile()
        {
            var draft = new PlayerProfile { Money = 37 };
            Assert.IsFalse(_saves.ProfileExists());
            Assert.AreSame(draft, _saves.CreateProfile(draft));
            Assert.AreEqual(37, new SaveService(_directory).LoadProfile().Money);
            Assert.Throws<InvalidOperationException>(() => _saves.CreateProfile(new PlayerProfile()));
        }

        // Manual saves must use unsaved volume changes instead of reloading the disk copy.
        [Test]
        public void CurrentSettingsRetainLiveChanges()
        {
            var settings = _saves.CurrentSettings;
            settings.MusicVolume = 0.35f;
            Assert.AreSame(settings, _saves.CurrentSettings);
            Assert.IsFalse(Directory.Exists(_directory));
            _saves.SaveSettings(_saves.CurrentSettings);
            Assert.AreEqual(0.35f, new SaveService(_directory).CurrentSettings.MusicVolume);
        }

        // Notify audio only after settings pass validation and reach disk.
        [Test]
        public void SettingsListenersReceiveSuccessfulChangesOnly()
        {
            int notifications = 0;
            float volume = 0f;
            _saves.SettingsChanged += settings =>
            {
                notifications++;
                volume = settings.MusicVolume;
            };

            _saves.SaveSettings(new GameSettings { MusicVolume = 0.3f });
            Assert.AreEqual(1, notifications);
            Assert.AreEqual(0.3f, volume);
            Assert.Throws<InvalidDataException>(() => _saves.SaveSettings(new GameSettings { MusicVolume = 2f }));
            Assert.AreEqual(1, notifications);
            _saves.LoadSettings();
            Assert.AreEqual(2, notifications);
            Assert.AreEqual(0.3f, volume);
        }

        // Confirm that readable JSON can be edited manually during development.
        [Test]
        public void ManualJsonEditsAreLoaded()
        {
            _saves.CreateProfile();
            string json = File.ReadAllText(ProfilePath);
            StringAssert.Contains("\"Version\": 1", json);
            File.WriteAllText(ProfilePath, json.Replace("\"Money\": 0", "\"Money\": 250"));
            Assert.AreEqual(250, _saves.LoadProfile().Money);
        }

        // Closing the profile must never allow a second save to replace lifetime progress.
        [Test]
        public void OnlyOneProfileCanBeCreated()
        {
            Assert.IsFalse(_saves.ProfileExists());
            Assert.Throws<FileNotFoundException>(() => _saves.LoadProfile());
            var profile = _saves.CreateProfile();
            profile.Statistics.FishCaught = 12;
            _saves.SaveCurrentProfile();
            Assert.Throws<InvalidOperationException>(() => _saves.CreateProfile());
            Assert.AreSame(profile, _saves.CurrentProfile);

            _saves.CloseProfile();
            Assert.IsNull(_saves.CurrentProfile);
            Assert.Throws<InvalidOperationException>(() => _saves.SaveCurrentProfile());
            Assert.Throws<InvalidOperationException>(() => _saves.CreateProfile());
            Assert.AreEqual(12, _saves.LoadProfile().Statistics.FishCaught);
            Assert.AreEqual(1, Directory.GetFiles(_directory, "profile*.json").Length);
        }

        // Recover the previous checkpoint after a truncated write or missing primary.
        [Test]
        public void RecoveryPreservesTheLastValidBackup()
        {
            var profile = _saves.CreateProfile();
            profile.Money = 10;
            _saves.SaveCurrentProfile();
            profile.Money = 20;
            _saves.SaveCurrentProfile();

            string backup = File.ReadAllText(BackupPath);
            File.WriteAllText(ProfilePath, "{");
            Assert.AreEqual(10, _saves.LoadProfile().Money);
            Assert.AreEqual(backup, File.ReadAllText(ProfilePath));
            Assert.AreEqual(backup, File.ReadAllText(BackupPath));

            File.Delete(ProfilePath);
            Assert.IsTrue(_saves.ProfileExists());
            Assert.Throws<InvalidOperationException>(() => _saves.CreateProfile());
            Assert.AreEqual(10, _saves.LoadProfile().Money);
        }

        // Verify that a blocked replacement leaves the original file and no temporary files.
        [Test]
        [Platform("Win")]
        public void FailedReplacementPreservesOriginalFile()
        {
            var profile = _saves.CreateProfile();
            string original = File.ReadAllText(ProfilePath);
            profile.Money = 15;
            using (File.Open(ProfilePath, FileMode.Open, FileAccess.Read, FileShare.Read))
            {
                Assert.Catch<IOException>(() => _saves.SaveCurrentProfile());
            }

            Assert.AreEqual(original, File.ReadAllText(ProfilePath));
            Assert.IsEmpty(Directory.GetFiles(_directory, "*.tmp"));
        }

        // Never roll back or overwrite an unsupported save even when a valid backup exists.
        [Test]
        public void FutureVersionsRemainUntouched()
        {
            _saves.CreateProfile();
            _saves.SaveCurrentProfile();
            const string future = "{\"Version\":999,\"Data\":{}}";
            File.WriteAllText(ProfilePath, future);
            Assert.Throws<NotSupportedException>(() => _saves.LoadProfile());
            Assert.Throws<NotSupportedException>(() => _saves.SaveCurrentProfile());
            Assert.AreEqual(future, File.ReadAllText(ProfilePath));
        }

        // Reject invalid progress before touching a valid file.
        [Test]
        public void ValidationProtectsExistingProgress()
        {
            var profile = _saves.CreateProfile();
            string original = File.ReadAllText(ProfilePath);
            profile.Experience = -1;
            Assert.Throws<InvalidDataException>(() => _saves.SaveCurrentProfile());
            Assert.AreEqual(original, File.ReadAllText(ProfilePath));
            File.WriteAllText(ProfilePath, "{\"Version\":1,\"Data\":{}}");
            Assert.Throws<InvalidDataException>(() => _saves.LoadProfile());
            Assert.AreSame(profile, _saves.CurrentProfile);
        }

        // Keep both damaged copies available for manual recovery.
        [Test]
        public void InvalidCopiesAreNeverSilentlyReset()
        {
            _saves.CreateProfile();
            File.WriteAllText(ProfilePath, "broken");
            File.WriteAllText(BackupPath, "also broken");
            Assert.Throws<InvalidDataException>(() => _saves.LoadProfile());
            Assert.AreEqual("broken", File.ReadAllText(ProfilePath));
            Assert.AreEqual("also broken", File.ReadAllText(BackupPath));
        }

        // Validate volume settings independently of player progress without creating a default file.
        [Test]
        public void SettingsAreIndependentOfPlayerProgress()
        {
            var settings = _saves.LoadSettings();
            Assert.IsFalse(Directory.Exists(_directory));
            settings.MusicVolume = 0.25f;
            _saves.SaveSettings(settings);
            _saves.CreateProfile();
            settings.MasterVolume = float.NaN;
            Assert.Throws<InvalidDataException>(() => _saves.SaveSettings(settings));
            Assert.AreEqual(0.25f, new SaveService(_directory).LoadSettings().MusicVolume);
        }
    }
}
