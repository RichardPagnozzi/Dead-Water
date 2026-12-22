using System;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class MainMenuView : ScreenView
    {
        private readonly Button _newGame;
        private readonly Button _continueGame;
        private readonly Button _settings;
        private readonly Button _collection;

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
        public MainMenuView(VisualElement root) : base(root)
        {
            _newGame = RequireElement<Button>("new-game");
            _continueGame = RequireElement<Button>("continue-game");
            _settings = RequireElement<Button>("settings");
            _collection = RequireElement<Button>("collection");
        }

        // Keep the continuation option visible even on first launch.
        public void SetContinueAvailable(bool available) => _continueGame.SetEnabled(available);
    }
}
