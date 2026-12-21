using System;
using DeadWater.Gameplay.Data;
using UnityEditor;
using UnityEngine;

namespace DeadWater.Editor
{
    [CustomEditor(typeof(GameDefinition), true)]
    public sealed class GameDefinitionEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var definition = (GameDefinition)target;
            if (definition.Id != AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(target)))
                EditorGUILayout.HelpBox("Waiting for database refresh. Use Dead Water > Database > Refresh Database if needed.", MessageType.Info);
            else
                EditorGUILayout.SelectableLabel(definition.Id, GUILayout.Height(EditorGUIUtility.singleLineHeight));
        }
    }

    [CustomEditor(typeof(GameDatabase))]
    public sealed class GameDatabaseEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("Refresh Database")) GameDatabaseTools.RefreshDatabase();
            }

            serializedObject.Update();
            using (new EditorGUI.DisabledScope(true))
                EditorGUILayout.PropertyField(serializedObject.FindProperty("definitions"), true);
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
