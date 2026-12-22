namespace DeadWater.Application.Persistence
{
    public interface ISaveService
    {
        PlayerProfile CurrentProfile { get; }
        GameSettings CurrentSettings { get; }
        event System.Action<GameSettings> SettingsChanged;

        // Check for a primary save or a recoverable backup.
        bool ProfileExists();

        // Persist a new profile without replacing existing progress.
        PlayerProfile CreateProfile(PlayerProfile initialProfile = null);

        // Replace the single profile while retaining the previous save as a backup.
        void ReplaceProfile();

        // Activate a validated profile, recovering from backup when necessary.
        PlayerProfile LoadProfile();

        // Write the current profile to disk.
        void SaveCurrentProfile();

        // Release the active profile without implicitly saving pending changes.
        void CloseProfile();

        // Return defaults only when no settings file or backup exists.
        GameSettings LoadSettings();

        // Save settings independently of player progress.
        void SaveSettings(GameSettings settings);
    }
}
