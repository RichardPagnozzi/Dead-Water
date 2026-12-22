using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class MainMenuView : MonoBehaviour
    {
        private Button _newGame;
        private Button _continueGame;
        private Button _settings;
        private Button _collection;

        public event Action NewGameRequested
        {
            add => _newGame.clicked += value;
            remove => _newGame.clicked -= value;
        }

        public event Action ContinueGameRequested
        {
            add => _continueGame.clicked += value;
            remove => _continueGame.clicked -= value;
        }

        public event Action SettingsRequested
        {
            add => _settings.clicked += value;
            remove => _settings.clicked -= value;
        }

        public event Action CollectionRequested
        {
            add => _collection.clicked += value;
            remove => _collection.clicked -= value;
        }

        // Bind the MainMenu layout to its controls.
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _newGame = root.Q<Button>("new-game");
            _continueGame = root.Q<Button>("continue-game");
            _settings = root.Q<Button>("settings");
            _collection = root.Q<Button>("collection");
        }

        // Keep the continuation option visible even on first launch.
        public void SetContinueAvailable(bool available) => _continueGame.SetEnabled(available);
    }
}
