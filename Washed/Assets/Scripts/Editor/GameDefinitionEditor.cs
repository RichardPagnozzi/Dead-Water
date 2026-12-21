using DeadWater.Gameplay.Data;
using UnityEditor;
using UnityEngine;

namespace DeadWater.Editor
{
    [CustomEditor(typeof(GameDefinition), true)]
    public sealed class GameDefinitionEditor : UnityEditor.Editor
    {
        // Show the editable fields and the stable ID assigned during refresh.
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();
            var definition = (GameDefinition)target;
            string assetPath = AssetDatabase.GetAssetPath(target);
            if (definition.Id != AssetDatabase.AssetPathToGUID(assetPath))
            {
                EditorGUILayout.HelpBox("Refresh the catalog under Dead Water > Database.", MessageType.Info);
            }
            else
            {
                EditorGUILayout.SelectableLabel(definition.Id, GUILayout.Height(EditorGUIUtility.singleLineHeight));
            }
        }
    }
}
