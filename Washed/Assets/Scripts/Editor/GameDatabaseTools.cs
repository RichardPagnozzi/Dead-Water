using System;
using System.Linq;
using DeadWater.Gameplay.Data;
using UnityEditor;
using UnityEngine;

namespace DeadWater.Editor
{
    internal static class GameDatabaseTools
    {
        private const string DatabaseMenu = "Dead Water/Database/";
        private const string RefreshMenu = DatabaseMenu + "Refresh Database";

        // Start asset creation in the selected Project folder.
        [MenuItem("Dead Water/Create/Game Definition")]
        private static void CreateGameDefinition()
        {
            ProjectWindowUtil.CreateAsset(ScriptableObject.CreateInstance<GameDefinition>(), "New Game Definition.asset");
        }

        // Select the shared catalog in the Project window.
        [MenuItem(DatabaseMenu + "Open Database")]
        private static void OpenDatabase()
        {
            var database = GameDatabase.LoadGameDatabase();
            Selection.activeObject = database;
            EditorGUIUtility.PingObject(database);
        }

        // Allow catalog writes only in Edit Mode.
        [MenuItem(RefreshMenu, true)]
        private static bool CanRefreshDatabase() => !EditorApplication.isPlayingOrWillChangePlaymode;

        // Synchronize the catalog with definition assets in stable ID order.
        [MenuItem(RefreshMenu)]
        internal static void RefreshDatabase()
        {
            var database = GameDatabase.LoadGameDatabase();
            var ids = FindDefinitionIds();
            var definitions = ids
                .Select(id => AssetDatabase.LoadAssetAtPath<GameDefinition>(AssetDatabase.GUIDToAssetPath(id)))
                .ToArray();
            if (definitions.Any(definition => definition == null))
            {
                throw new InvalidOperationException("Could not load all definitions. Check asset import errors.");
            }

            using var catalog = new SerializedObject(database);
            var definitionList = catalog.FindProperty("definitions");
            if (definitionList.arraySize != ids.Length)
            {
                definitionList.arraySize = ids.Length;
            }

            for (int i = 0; i < ids.Length; i++)
            {
                var definition = definitions[i];
                SynchronizeDefinitionId(definition, ids[i]);

                var slot = definitionList.GetArrayElementAtIndex(i);
                if (slot.objectReferenceValue != definition)
                {
                    slot.objectReferenceValue = definition;
                }
            }

            if (catalog.ApplyModifiedPropertiesWithoutUndo())
            {
                AssetDatabase.SaveAssetIfDirty(database);
            }
        }

        // Save the asset GUID when a definition is created or duplicated.
        private static void SynchronizeDefinitionId(GameDefinition definition, string id)
        {
            if (definition.Id == id)
            {
                return;
            }

            using var asset = new SerializedObject(definition);
            asset.FindProperty("id").stringValue = id;
            asset.ApplyModifiedPropertiesWithoutUndo();
            AssetDatabase.SaveAssetIfDirty(definition);
        }

        // Report missing definitions and IDs that no longer match their assets.
        [MenuItem(DatabaseMenu + "Validate Database")]
        private static void ValidateDatabase()
        {
            var database = GameDatabase.LoadGameDatabase();
            var entries = database.CreateDefinitionIndex().GetAllDefinitions<GameDefinition>();
            if (entries.Count != FindDefinitionIds().Length ||
                entries.Any(entry => entry.Id != AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(entry))))
            {
                Debug.LogError("Game database is out of date. Use Dead Water > Database > Refresh Database.", database);
                return;
            }

            Debug.Log($"Game database validated. {entries.Count} definitions.", database);
        }

        // Sort asset GUIDs to keep the catalog stable across refreshes.
        private static string[] FindDefinitionIds()
        {
            var ids = AssetDatabase.FindAssets("t:GameDefinition", new[] { "Assets" });
            Array.Sort(ids, StringComparer.Ordinal);
            return ids;
        }
    }
}
