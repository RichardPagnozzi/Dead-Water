using System;
using System.Linq;
using DeadWater.Presentation.UI;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Editor
{
    internal sealed class UIDatabaseTools : AssetPostprocessor
    {
        internal const string ScreenDirectory = "Assets/UI/Screens";

        // Defer writes until the layout importer has finished processing the entire batch.
        private static void OnPostprocessAllAssets(string[] imported, string[] deleted,
            string[] moved, string[] movedFrom, bool didDomainReload)
        {
            if (didDomainReload || imported.Any(IsScreenAsset) || deleted.Any(IsScreenAsset) ||
                moved.Any(IsScreenAsset) || movedFrom.Any(IsScreenAsset))
            {
                EditorApplication.delayCall -= RefreshUIDatabase;
                EditorApplication.delayCall += RefreshUIDatabase;
            }
        }

        // Include folder moves as well as individual UXML changes.
        private static bool IsScreenAsset(string path) =>
            path.StartsWith(ScreenDirectory + "/", StringComparison.Ordinal);

        // Select the catalog used by the persistent UI document.
        [MenuItem("Dead Water/UI/Open UI Database")]
        private static void OpenUIDatabase()
        {
            Selection.activeObject = Resources.Load<UIDatabase>(UIDatabase.ResourcePath);
        }

        // Rebuild layout references in a stable order and reject ambiguous screen names.
        [MenuItem("Dead Water/UI/Refresh UI Database")]
        private static void RefreshUIDatabase()
        {
            var database = Resources.Load<UIDatabase>(UIDatabase.ResourcePath);
            if (database == null || EditorApplication.isPlayingOrWillChangePlaymode)
            {
                return;
            }

            var layouts = AssetDatabase.FindAssets("t:VisualTreeAsset", new[] { ScreenDirectory })
                .Select(AssetDatabase.GUIDToAssetPath)
                .Select(AssetDatabase.LoadAssetAtPath<VisualTreeAsset>)
                .ToArray();
            if (layouts.Length == 0 || layouts.Any(asset => asset == null))
            {
                Debug.LogError("Check the UXML imports before refreshing the UI database.");
                return;
            }

            var duplicate = layouts.GroupBy(asset => asset.name).FirstOrDefault(group => group.Count() > 1);
            if (duplicate != null)
            {
                Debug.LogError($"Duplicate UXML layout name '{duplicate.Key}'.");
                return;
            }

            Array.Sort(layouts, (left, right) => string.CompareOrdinal(left.name, right.name));
            using var serialized = new SerializedObject(database);
            var entries = serialized.FindProperty("layouts");
            if (entries.arraySize != layouts.Length)
            {
                entries.arraySize = layouts.Length;
            }

            for (int i = 0; i < layouts.Length; i++)
            {
                var entry = entries.GetArrayElementAtIndex(i);
                if (entry.objectReferenceValue != layouts[i])
                {
                    entry.objectReferenceValue = layouts[i];
                }
            }

            if (serialized.ApplyModifiedPropertiesWithoutUndo())
            {
                AssetDatabase.SaveAssetIfDirty(database);
            }
        }
    }
}
