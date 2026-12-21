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

        [MenuItem("Dead Water/Create/Game Definition")]
        private static void CreateGameDefinition()
        {
            ProjectWindowUtil.CreateAsset(ScriptableObject.CreateInstance<GameDefinition>(), "New Game Definition.asset");
        }

        [MenuItem(DatabaseMenu + "Open Database")]
        private static void OpenDatabase()
        {
            var database = LoadGameDatabase();
            Selection.activeObject = database;
            EditorGUIUtility.PingObject(database);
        }

        [MenuItem(RefreshMenu, true)]
        private static bool CanRefreshDatabase() => !EditorApplication.isPlayingOrWillChangePlaymode;

        [MenuItem(RefreshMenu)]
        internal static void RefreshDatabase()
        {
            var database = LoadGameDatabase();
            var ids = FindDefinitionIds();
            var definitions = ids.Select(id => AssetDatabase.LoadAssetAtPath<GameDefinition>(
                AssetDatabase.GUIDToAssetPath(id))).ToArray();
            if (definitions.Any(definition => definition == null))
                throw new InvalidOperationException("Could not load all definitions. Check asset import errors.");

            using var catalog = new SerializedObject(database);
            var list = catalog.FindProperty("definitions");
            if (list.arraySize != ids.Length) list.arraySize = ids.Length;
            for (int i = 0; i < ids.Length; i++)
            {
                var definition = definitions[i];
                if (definition.Id != ids[i])
                {
                    using var asset = new SerializedObject(definition);
                    asset.FindProperty("id").stringValue = ids[i];
                    asset.ApplyModifiedPropertiesWithoutUndo();
                    AssetDatabase.SaveAssetIfDirty(definition);
                }

                var slot = list.GetArrayElementAtIndex(i);
                if (slot.objectReferenceValue != definition) slot.objectReferenceValue = definition;
            }
            if (catalog.ApplyModifiedPropertiesWithoutUndo()) AssetDatabase.SaveAssetIfDirty(database);
        }

        [MenuItem(DatabaseMenu + "Validate Database")]
        private static void ValidateDatabase()
        {
            var database = LoadGameDatabase();
            var entries = database.CreateDefinitionIndex().GetAllDefinitions<GameDefinition>();
            if (entries.Count != FindDefinitionIds().Length ||
                entries.Any(entry => entry.Id != AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(entry))))
            {
                Debug.LogError("Game database is out of date. Use Dead Water > Database > Refresh Database.", database);
                return;
            }
            Debug.Log($"Game database validated. {entries.Count} definitions.", database);
        }

        private static GameDatabase LoadGameDatabase()
        {
            var database = Resources.Load<GameDatabase>(GameDatabase.ResourcePath);
            if (database == null)
                throw new InvalidOperationException($"Missing Resources/{GameDatabase.ResourcePath}.asset");
            return database;
        }

        private static string[] FindDefinitionIds()
        {
            var ids = AssetDatabase.FindAssets("t:GameDefinition", new[] { "Assets" });
            Array.Sort(ids, StringComparer.Ordinal);
            return ids;
        }
    }
}
