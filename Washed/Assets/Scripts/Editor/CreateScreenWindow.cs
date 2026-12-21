using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

namespace DeadWater.Editor
{
    internal sealed class CreateScreenWindow : EditorWindow
    {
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
            EditorGUILayout.HelpBox("Use a name like FishMarket. Connect the presenter in SceneCoordinator.",
                MessageType.Info);
            bool valid = Regex.IsMatch(_screenName, "^[A-Z][a-zA-Z0-9]{0,63}$") &&
                !Regex.IsMatch(_screenName, "^(CON|PRN|AUX|NUL|COM[1-9]|LPT[1-9])$", RegexOptions.IgnoreCase);
            using (new EditorGUI.DisabledScope(!valid || EditorApplication.isPlayingOrWillChangePlaymode))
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
            string folder = $"{UIDatabaseTools.ScreenDirectory}/{name}";
            string view = $"Assets/Scripts/Presentation/UI/{name}View.cs";
            string presenter = $"Assets/Scripts/Application/UI/{name}Presenter.cs";
            if (Directory.Exists(folder) || File.Exists(view) || File.Exists(presenter) ||
                Directory.EnumerateFiles(UIDatabaseTools.ScreenDirectory, $"{name}.uxml", SearchOption.AllDirectories).Any())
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
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{{
    public sealed class {name}View : ScreenView
    {{
        private readonly Button _back;

        public event Action BackButtonClicked
        {{
            add => _back.clicked += value;
            remove => _back.clicked -= value;
        }}

        // Bind the back button to the generated layout.
        public {name}View(VisualElement root) : base(root)
        {{
            _back = RequireElement<Button>(""back"");
        }}
    }}
}}");
            WriteNewFile(presenter, $@"using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{{
    public sealed class {name}Presenter : ScreenPresenter<{name}View>
    {{
        // Return to the previous screen when the player selects Back.
        public {name}Presenter({name}View view, IUIService navigation) : base(view, navigation)
        {{
            View.BackButtonClicked += GoBack;
        }}

        // Release the back button when navigation closes the screen.
        protected override void RemoveListeners() => View.BackButtonClicked -= GoBack;
    }}
}}");
            AssetDatabase.Refresh();
            return true;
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
