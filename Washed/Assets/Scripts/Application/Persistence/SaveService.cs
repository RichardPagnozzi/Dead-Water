using System;
using System.IO;

namespace DeadWater.Application.Persistence
{
    public sealed class SaveService : ISaveService
    {
        private readonly SaveFile<PlayerProfile> _profile;
        private readonly SaveFile<GameSettings> _settings;

        public PlayerProfile CurrentProfile { get; private set; }

        // Resolve storage paths without creating files during application startup.
        public SaveService(string directory)
        {
            string root = Path.GetFullPath(directory);
            // Keep the original filename so existing progress and backups remain usable.
            _profile = new SaveFile<PlayerProfile>(Path.Combine(root, "profile-1.json"),
                profile => profile.ValidateProfile());
            _settings = new SaveFile<GameSettings>(Path.Combine(root, "settings.json"),
                settings => settings.ValidateSettings());
        }

        // Protect existing progress even when only the backup remains.
        public bool ProfileExists() => _profile.Exists;

        // Activate a new profile only after its first save succeeds.
        public PlayerProfile CreateProfile()
        {
            var profile = new PlayerProfile();
            _profile.CreateSave(profile);
            CurrentProfile = profile;
            return profile;
        }

        // Keep the active profile intact if reloading fails.
        public PlayerProfile LoadProfile()
        {
            if (!_profile.Exists)
            {
                throw new FileNotFoundException("No saved profile or backup exists.");
            }

            CurrentProfile = _profile.LoadSave();
            return CurrentProfile;
        }

        // Prevent accidental writes before a profile has been loaded.
        public void SaveCurrentProfile()
        {
            if (CurrentProfile == null)
            {
                throw new InvalidOperationException("Create or load a profile before saving.");
            }

            _profile.WriteSave(CurrentProfile);
        }

        // Discard the in-memory session without deleting the saved profile.
        public void CloseProfile()
        {
            CurrentProfile = null;
        }

        // Leave first-launch defaults in memory until the player saves settings.
        public GameSettings LoadSettings() => _settings.Exists ? _settings.LoadSave() : new GameSettings();

        // Persist device settings independently of player progress.
        public void SaveSettings(GameSettings settings) => _settings.WriteSave(settings);
    }
}
