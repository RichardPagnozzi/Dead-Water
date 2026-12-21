using System;
using System.Linq;
using DeadWater.Gameplay.Data;
using UnityEditor;

namespace DeadWater.Editor
{
    internal sealed class GameDefinitionPostprocessor : AssetPostprocessor
    {
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted,
            string[] moved, string[] movedFrom, bool didDomainReload)
        {
            // Deleted assets no longer have a type. A folder deletion can remove many definitions.
            if (!didDomainReload && !imported.Any(IsDefinitionAsset) &&
                !moved.Any(IsDefinitionAsset) && !deleted.Any(IsProjectAsset)) return;

            // Coalesce import batches and wait until Unity permits asset writes.
            EditorApplication.delayCall -= RefreshDatabaseWhenReady;
            EditorApplication.delayCall += RefreshDatabaseWhenReady;
        }

        private static bool IsDefinitionAsset(string path)
        {
            if (!IsProjectAsset(path)) return false;
            if (AssetDatabase.IsValidFolder(path)) return true;
            return path.EndsWith(".asset", StringComparison.OrdinalIgnoreCase) &&
                typeof(GameDefinition).IsAssignableFrom(AssetDatabase.GetMainAssetTypeAtPath(path));
        }

        private static bool IsProjectAsset(string path) =>
            path.StartsWith("Assets/", StringComparison.Ordinal);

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

        private static void RefreshDatabaseAfterPlayMode(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredEditMode) return;
            EditorApplication.playModeStateChanged -= RefreshDatabaseAfterPlayMode;
            RefreshDatabaseWhenReady();
        }
    }
}
