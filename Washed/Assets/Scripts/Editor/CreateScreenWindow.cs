using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Editor
{
    internal sealed class CreateScreenWindow : EditorWindow
    {
        private const string ScreenDirectory = "Assets/UI/Screens";
        private const string PrefabDirectory = "Assets/Resources/DeadWater/UI";
        private const string PendingScreen = "DeadWater.PendingScreen";
        private string _screenName = "";

        // Ask for one name to keep the layout and both C# types consistent.
        [MenuItem("Dead Water/UI/Create Screen")]
        private static void OpenScreenCreator()
        {
            var window = GetWindow<CreateScreenWindow>(true, "Create Screen");
            window.minSize = new Vector2(360, 110);
        }

        // Keep invalid type names and filesystem paths out of the generated files.
        private void OnGUI()
        {
            _screenName = EditorGUILayout.TextField("Screen name", _screenName);
            EditorGUILayout.HelpBox("Use a name like FishMarket. The prefab will be selected after scripts compile.",
                MessageType.Info);
            bool valid = Regex.IsMatch(_screenName, "^[A-Z][a-zA-Z0-9]{0,63}$") &&
                !Regex.IsMatch(_screenName, "^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])$", RegexOptions.IgnoreCase);
            using (new EditorGUI.DisabledScope(!valid || EditorApplication.isCompiling || EditorApplication.isPlayingOrWillChangePlaymode))
            {
                if (GUILayout.Button("Create Screen") && CreateScreenFiles(_screenName))
                {
                    Close();
                }
            }
        }

        // Generate a back-enabled screen without replacing existing layouts or scripts.
        private static bool CreateScreenFiles(string name)
        {
            string folder = $"{ScreenDirectory}/{name}";
            string view = $"Assets/Scripts/Presentation/UI/{name}View.cs";
            string presenter = $"Assets/Scripts/Application/UI/{name}Presenter.cs";
            if (File.Exists($"{PrefabDirectory}/{name}.prefab") || Directory.Exists(folder) || File.Exists(view) || File.Exists(presenter) ||
                Directory.EnumerateFiles(ScreenDirectory, $"{name}.uxml", SearchOption.AllDirectories).Any())
            {
                EditorUtility.DisplayDialog("Screen already exists", "Choose a different screen name.", "OK");
                return false;
            }

            Directory.CreateDirectory(folder);
            WriteNewFile($"{folder}/{name}.uxml", $@"<ui:UXML xmlns:ui=""UnityEngine.UIElements"">
    <Style src=""../../Styles/Theme.uss"" />
    <Style src=""{name}.uss"" />
    <ui:VisualElement class=""page"">
        <ui:VisualElement class=""card"">
            <ui:Label text=""{ObjectNames.NicifyVariableName(name)}"" class=""title"" />
            <ui:Button name=""back"" text=""Back"" class=""action"" />
        </ui:VisualElement>
    </ui:VisualElement>
</ui:UXML>");
            WriteNewFile($"{folder}/{name}.uss", ".card { max-width: 94%; }");
            WriteNewFile(view, $@"using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class {name}View : MonoBehaviour
    {{
        private Button _back;

        public event Action BackRequested
        {{
            add => _back.clicked += value;
            remove => _back.clicked -= value;
        }}

        // Bind the back button each time the document is enabled.
        private void OnEnable()
        {{
            _back = GetComponent<UIDocument>().rootVisualElement.Q<Button>(""back"");
        }}
    }}
}}");
            WriteNewFile(presenter, $@"using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{{
    [RequireComponent(typeof({name}View))]
    public sealed class {name}Presenter : MonoBehaviour
    {{
        private {name}View _view;
        private UIManager _ui;

        // Receive navigation before the prefab is enabled.
        [Inject]
        public void InitializePresenter(UIManager ui) => _ui = ui;

        // Connect the back button to scene navigation.
        private void OnEnable()
        {{
            _view = GetComponent<{name}View>();
            _view.BackRequested += _ui.GoBack;
        }}

        // Release the button callback when the prefab closes.
        private void OnDisable() => _view.BackRequested -= _ui.GoBack;
    }}
}}");
            SessionState.SetString(PendingScreen, name);
            AssetDatabase.Refresh();
            return true;
        }

        // Wait for both generated MonoBehaviours to compile before building the prefab.
        [UnityEditor.Callbacks.DidReloadScripts]
        private static void SchedulePrefabCreation()
        {
            if (!string.IsNullOrEmpty(SessionState.GetString(PendingScreen, "")))
            {
                EditorApplication.delayCall += CreateScreenPrefab;
            }
        }

        // Assemble the same three components used by the built-in screens.
        private static void CreateScreenPrefab()
        {
            string name = SessionState.GetString(PendingScreen, "");
            string path = $"{PrefabDirectory}/{name}.prefab";
            var view = AssetDatabase.LoadAssetAtPath<MonoScript>($"Assets/Scripts/Presentation/UI/{name}View.cs");
            var presenter = AssetDatabase.LoadAssetAtPath<MonoScript>($"Assets/Scripts/Application/UI/{name}Presenter.cs");
            var layout = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>($"{ScreenDirectory}/{name}/{name}.uxml");
            var panel = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/UI/DeadWaterPanel.asset");
            if (view?.GetClass() == null || presenter?.GetClass() == null || layout == null || panel == null)
            {
                Debug.LogError($"Check the scripts, layout and panel settings for {name}.");
                return;
            }

            SessionState.EraseString(PendingScreen);
            if (File.Exists(path))
            {
                return;
            }

            var screen = new GameObject(name) { layer = LayerMask.NameToLayer("UI") };
            try
            {
                screen.SetActive(false);
                var document = screen.AddComponent<UIDocument>();
                document.panelSettings = panel;
                document.visualTreeAsset = layout;
                screen.AddComponent(view.GetClass());
                screen.AddComponent(presenter.GetClass());
                screen.SetActive(true);
                Selection.activeObject = PrefabUtility.SaveAsPrefabAsset(screen, path);
            }
            finally
            {
                DestroyImmediate(screen);
            }
        }

        // Refuse to truncate a file even if it appeared after the initial checks.
        private static void WriteNewFile(string path, string contents)
        {
            using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write);
            using var writer = new StreamWriter(stream);
            writer.WriteLine(contents);
        }
    }
}
