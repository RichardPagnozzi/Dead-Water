using System;
using DeadWater.Gameplay.Data;
using UnityEditor;
using UnityEngine;

namespace DeadWater.Editor
{
    [CustomEditor(typeof(GameDatabase))]
    public sealed class GameDatabaseEditor : UnityEditor.Editor
    {
        // Show catalog entries, refresh controls, and validation errors.
        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("Refresh Database"))
                {
                    GameDatabaseTools.RefreshDatabase();
                }
            }

            serializedObject.Update();
            using (new EditorGUI.DisabledScope(true))
            {
                EditorGUILayout.PropertyField(serializedObject.FindProperty("definitions"), true);
            }

            try
            {
                ((GameDatabase)target).CreateDefinitionIndex();
            }
            catch (InvalidOperationException error)
            {
                EditorGUILayout.HelpBox(error.Message, MessageType.Error);
            }
        }
    }
}
