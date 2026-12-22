using System;
using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{
    [RequireComponent(typeof(MainMenuView))]
    public sealed class MainMenuPresenter : MonoBehaviour
    {
        private MainMenuView _view;
        private UIManager _ui;
        private GameFlow _flow;
        private ISaveService _saves;

        // Receive external services before the prefab is enabled.
        [Inject]
        public void InitializePresenter(UIManager ui, GameFlow flow, ISaveService saves)
        {
            _ui = ui;
            _flow = flow;
            _saves = saves;
        }

        // Connect the presenter to the current document controls.
        private void OnEnable()
        {
            _view = GetComponent<MainMenuView>();
            _view.SetContinueAvailable(HasProfile());
            _view.NewGameRequested += RequestNewGame;
            _view.ContinueGameRequested += ContinueGame;
            _view.SettingsRequested += OpenSettings;
            _view.CollectionRequested += OpenCollection;
        }

        // Check that preferences are readable before opening their editor.
        private void OpenSettings()
        {
            try
            {
                _ = _saves.CurrentSettings;
                _ui.Show("Settings");
            }
            catch (Exception error)
            {
                _ui.ReportError(error, "Could not load settings.");
            }
        }

        // Include recoverable backups when deciding whether progress exists.
        private bool HasProfile() => _saves.CurrentProfile != null || _saves.ProfileExists();

        // Require explicit confirmation before replacing the single save.
        private void RequestNewGame()
        {
            if (HasProfile())
            {
                ConfirmationPresenter.ShowConfirmation(_ui, "Replace your save? All progress and lifetime stats will reset.",
                    "Replace save", () => _ui.RunGameAction(_flow.RestartGameAsync));
                return;
            }

            _ui.RunGameAction(_flow.StartNewGameAsync);
        }

        // Resume the existing profile in the harbor.
        private void ContinueGame() => _ui.RunGameAction(_flow.ContinueGameAsync);

        // Read stored cargo without starting a new game.
        private void OpenCollection()
        {
            try
            {
                if (_saves.CurrentProfile == null && _saves.ProfileExists())
                {
                    _saves.LoadProfile();
                }

                _ui.Show("Collection");
            }
            catch (Exception error)
            {
                _ui.ReportError(error, "Cannot open your profile.");
            }
        }

        // Stop accepting menu actions after leaving the scene.
        private void OnDisable()
        {
            _view.NewGameRequested -= RequestNewGame;
            _view.ContinueGameRequested -= ContinueGame;
            _view.SettingsRequested -= OpenSettings;
            _view.CollectionRequested -= OpenCollection;
        }
    }
}
