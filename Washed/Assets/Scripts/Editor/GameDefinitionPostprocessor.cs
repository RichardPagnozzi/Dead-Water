using System;
using System.Linq;
using DeadWater.Gameplay.Data;
using UnityEditor;

namespace DeadWater.Editor
{
    internal sealed class GameDefinitionPostprocessor : AssetPostprocessor
    {
        // Schedule one catalog refresh after relevant imports, moves, or deletions.
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted,
            string[] moved, string[] movedFrom, bool didDomainReload)
        {
            // Deleted assets no longer have a type. A folder deletion can remove many definitions.
            bool needsRefresh = didDomainReload || imported.Any(IsDefinitionOrFolder) ||
                moved.Any(IsDefinitionOrFolder) || deleted.Any(IsProjectAsset);
            if (!needsRefresh)
            {
                return;
            }

            // Coalesce import batches and wait until Unity permits asset writes.
            EditorApplication.delayCall -= RefreshDatabaseWhenReady;
            EditorApplication.delayCall += RefreshDatabaseWhenReady;
        }

        // Identify definitions and folders that may contain them.
        private static bool IsDefinitionOrFolder(string path)
        {
            if (!IsProjectAsset(path))
            {
                return false;
            }

            if (AssetDatabase.IsValidFolder(path))
            {
                return true;
            }

            return path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase) &&
                typeof(GameDefinition).IsAssignableFrom(AssetDatabase.GetMainAssetTypeAtPath(path));
        }

        // Limit automatic refreshes to the project's Assets directory.
        private static bool IsProjectAsset(string path) =>
            path.StartsWith("Assets/", StringComparison.Ordinal);

        // Defer catalog writes until Unity returns to Edit Mode.
        private static void RefreshDatabaseWhenReady()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                EditorApplication.playModeStateChanged -= RefreshDatabaseAfterPlayMode;
                EditorApplication.playModeStateChanged += RefreshDatabaseAfterPlayMode;
                return;
            }

            GameDatabaseTools.RefreshDatabase();
        }

        // Resume the pending refresh once after leaving Play Mode.
        private static void RefreshDatabaseAfterPlayMode(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredEditMode)
            {
                return;
            }

            EditorApplication.playModeStateChanged -= RefreshDatabaseAfterPlayMode;
            RefreshDatabaseWhenReady();
        }
    }
}
