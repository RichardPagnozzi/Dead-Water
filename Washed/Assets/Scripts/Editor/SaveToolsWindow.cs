using System;
using System.IO;
using DeadWater.Application;
using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
using UnityEditor;
using UnityEngine;
using VContainer;

namespace DeadWater.Editor
{
    internal sealed class SaveToolsWindow : EditorWindow
    {
        private const string Menu = "Dead Water/Saves/";
        private static SandboxScope ActiveSandbox =>
            EditorApplication.isPlaying ? FindAnyObjectByType<SandboxScope>() : null;

        private static string SaveDirectory => ActiveSandbox != null
            ? ActiveSandbox.SaveDirectory
            : ApplicationLifetimeScope.SaveDirectory;

        private ISaveService _saves;
        private PlayerProfile _newProfile;
        private string _originalJson;
        private string _loadedDirectory;
        private Vector2 _scroll;
        [SerializeField] private bool showSettings;

        private string FilePath => Path.Combine(SaveDirectory,
            showSettings ? SaveService.SettingsFileName : SaveService.ProfileFileName);

        // Open the actual persistent data directory, including on first launch.
        [MenuItem(Menu + "Open Save Folder", false, 1)]
        private static void OpenSaveFolder()
        {
            Directory.CreateDirectory(SaveDirectory);
            EditorUtility.OpenWithDefaultApp(SaveDirectory);
        }

        // Show the active profile or prepare a new unsaved profile.
        [MenuItem(Menu + "View Player Profile", false, 12)]
        private static void ViewPlayerProfile() => OpenSaveWindow(false);

        // Show the current device settings, including unsaved volume changes.
        [MenuItem(Menu + "View Settings", false, 13)]
        private static void ViewSettings() => OpenSaveWindow(true);

        // Save the profile shown in the editor or the running game's active profile.
        [MenuItem(Menu + "Save Profile", false, 23)]
        private static void SaveProfile() => OpenSaveWindow(false).SaveDisplayedData();

        // Persist the same settings instance used by the running game.
        [MenuItem(Menu + "Save Settings", false, 24)]
        private static void SaveSettings() => OpenSaveWindow(true).SaveDisplayedData();

        // Keep separate windows so editing settings cannot discard a profile draft.
        private static SaveToolsWindow OpenSaveWindow(bool settings)
        {
            foreach (var existing in Resources.FindObjectsOfTypeAll<SaveToolsWindow>())
            {
                if (existing.showSettings == settings)
                {
                    existing.Focus();
                    return existing;
                }
            }

            var window = CreateInstance<SaveToolsWindow>();
            window.showSettings = settings;
            window.titleContent = new GUIContent(settings ? "Game Settings" : "Player Profile");
            window.Show();
            return window;
        }

        // Never carry editor drafts into a live session or back into Edit Mode.
        private void OnEnable()
        {
            EditorApplication.playModeStateChanged += ClearSessionOnModeChange;
        }

        // Release the editor callback when the window closes.
        private void OnDisable()
        {
            EditorApplication.playModeStateChanged -= ClearSessionOnModeChange;
        }

        // Resolve fresh service references after Unity switches modes.
        private void ClearSessionOnModeChange(PlayModeStateChange state)
        {
            _saves = null;
            _newProfile = null;
            Repaint();
        }

        // Resolve sandbox saves locally and discard cached references when the target changes.
        private void LoadDisplayedData()
        {
            string directory = SaveDirectory;
            if (_saves != null && _loadedDirectory == directory)
            {
                return;
            }

            _newProfile = null;
            ISaveService saves;
            if (EditorApplication.isPlaying)
            {
                VContainer.Unity.LifetimeScope root = ActiveSandbox;
                if (root == null)
                {
                    root = FindAnyObjectByType<ApplicationLifetimeScope>();
                }

                if (root == null || root.Container == null)
                {
                    throw new InvalidOperationException("The application scope is not ready.");
                }

                saves = root.Container.Resolve<ISaveService>();
            }
            else
            {
                saves = new SaveService(SaveDirectory);
            }

            if (showSettings)
            {
                _ = saves.CurrentSettings;
            }
            else if (saves.CurrentProfile == null)
            {
                if (saves.ProfileExists())
                {
                    saves.LoadProfile();
                }
                else
                {
                    _newProfile = new PlayerProfile();
                }
            }

            _originalJson = ReadSavedJson();
            _loadedDirectory = directory;
            _saves = saves;
        }

        // Detect manual edits made in a text editor while the window is open.
        private string ReadSavedJson() => File.Exists(FilePath) ? File.ReadAllText(FilePath) : null;

        // Keep validation and file errors visible without discarding the editor draft.
        private void SaveDisplayedData()
        {
            try
            {
                WriteDisplayedData();
            }
            catch (Exception error) when (IsSaveError(error))
            {
                EditorUtility.DisplayDialog("Could not save", error.Message, "OK");
            }
        }

        // Identify expected save failures without masking unrelated editor errors.
        private static bool IsSaveError(Exception error) =>
            error is IOException or InvalidDataException or InvalidOperationException
                or NotSupportedException or UnauthorizedAccessException;

        // Send manual saves through the same validation and backup path as gameplay.
        private void WriteDisplayedData()
        {
            LoadDisplayedData();
            if (!EditorApplication.isPlaying && _originalJson != ReadSavedJson())
            {
                EditorUtility.DisplayDialog("Save changed on disk",
                    "Close and reopen this window to load the latest file. Nothing was overwritten.", "OK");
                return;
            }

            if (showSettings)
            {
                _saves.SaveSettings(_saves.CurrentSettings);
            }
            else if (_saves.CurrentProfile != null)
            {
                _saves.SaveCurrentProfile();
            }
            else if (_newProfile != null)
            {
                _saves.CreateProfile(_newProfile);
                _newProfile = null;
            }
            else
            {
                throw new InvalidOperationException("The profile was closed. Reopen the profile window.");
            }

            _originalJson = ReadSavedJson();
            ShowNotification(new GUIContent("Saved"));
            Debug.Log($"Saved {FilePath}");
        }

        // Display editable values and keep disk writes behind an explicit save action.
        private void OnGUI()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode != EditorApplication.isPlaying)
            {
                return;
            }

            try
            {
                LoadDisplayedData();
            }
            catch (Exception error) when (IsSaveError(error))
            {
                EditorGUILayout.HelpBox(error.Message, MessageType.Error);
                return;
            }

            string notice = EditorApplication.isPlaying
                ? "Editing live data. Save to keep changes on disk."
                : "Save before closing this window or entering Play Mode.";
            if (ActiveSandbox != null)
            {
                notice = "Sandbox data only. The next session starts fresh.";
            }

            EditorGUILayout.HelpBox(notice, MessageType.Info);
            using (var scroll = new EditorGUILayout.ScrollViewScope(_scroll))
            {
                _scroll = scroll.scrollPosition;
                if (showSettings)
                {
                    DrawSettingsFields(_saves.CurrentSettings);
                }
                else if ((_saves.CurrentProfile ?? _newProfile) is PlayerProfile profile)
                {
                    DrawProfileFields(profile);
                }
                else
                {
                    EditorGUILayout.HelpBox("Profile closed. Reopen this window.", MessageType.Info);
                    return;
                }
            }

            if (GUILayout.Button(showSettings ? "Save Settings" : "Save Profile"))
            {
                SaveDisplayedData();
            }
        }

        // Edit permanent progress while preserving each boat's definition ID.
        private static void DrawProfileFields(PlayerProfile profile)
        {
            profile.Experience = EditorGUILayout.LongField("Experience", profile.Experience);
            profile.Money = EditorGUILayout.LongField("Money", profile.Money);
            EditorGUILayout.LabelField("Lifetime Statistics", EditorStyles.boldLabel);
            var stats = profile.Statistics;
            stats.EnemiesDefeated = EditorGUILayout.LongField("Enemies defeated", stats.EnemiesDefeated);
            stats.FishCaught = EditorGUILayout.LongField("Fish caught", stats.FishCaught);
            stats.HighestWave = EditorGUILayout.IntField("Highest wave", stats.HighestWave);
            EditorGUILayout.LabelField($"Owned boats ({profile.Boats.Count})", EditorStyles.boldLabel);
            foreach (var boat in profile.Boats)
            {
                EditorGUILayout.LabelField(boat.DefinitionId);
                boat.PurchasedSlots = EditorGUILayout.IntField("Purchased slots", boat.PurchasedSlots);
            }
        }

        // Keep all audio settings within their supported range.
        private static void DrawSettingsFields(GameSettings settings)
        {
            settings.MasterVolume = EditorGUILayout.Slider("Master", settings.MasterVolume, 0f, 1f);
            settings.MusicVolume = EditorGUILayout.Slider("Music", settings.MusicVolume, 0f, 1f);
            settings.EffectsVolume = EditorGUILayout.Slider("Effects", settings.EffectsVolume, 0f, 1f);
        }

        // Prevent resets while a running game could write the old data back.
        [MenuItem(Menu + "Reset Save Data", true)]
        private static bool CanResetSaveData() => !EditorApplication.isPlayingOrWillChangePlaymode;

        // Archive only the known save files after confirming the loss of unsaved edits.
        [MenuItem(Menu + "Reset Save Data", false, 40)]
        private static void ResetSaveData()
        {
            if (!EditorUtility.DisplayDialog("Reset Dead Water saves?",
                "Archive the profile, lifetime statistics, settings and backups, then close both windows. " +
                "Unsaved edits will be lost.", "Archive and Reset", "Cancel"))
            {
                return;
            }

            string archive = Path.Combine(SaveDirectory, "Archive", DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fffffff"));
            foreach (string name in new[] { SaveService.ProfileFileName, SaveService.SettingsFileName })
            {
                foreach (string file in new[] { name, Path.ChangeExtension(name, ".bak") })
                {
                    string path = Path.Combine(SaveDirectory, file);
                    if (File.Exists(path))
                    {
                        Directory.CreateDirectory(archive);
                        File.Move(path, Path.Combine(archive, file));
                    }
                }
            }

            foreach (var window in Resources.FindObjectsOfTypeAll<SaveToolsWindow>())
            {
                window.Close();
            }

            Debug.Log(Directory.Exists(archive) ? $"Previous saves archived in {archive}" : "No saved files to reset.");
        }
    }
}
