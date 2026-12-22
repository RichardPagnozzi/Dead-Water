using System;
using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class MainMenuPresenter : ScreenPresenter<MainMenuView>
    {
        private readonly SceneCoordinator _coordinator;
        private readonly ISaveService _saves;
        private readonly GameFlow _flow;

        // Connect the four menu actions and reflect save availability.
        public MainMenuPresenter(MainMenuView view, IUIService navigation, SceneCoordinator coordinator,
            ISaveService saves, GameFlow flow)
            : base(view, navigation)
        {
            _coordinator = coordinator;
            _saves = saves;
            _flow = flow;
            View.SetContinueAvailable(HasProfile());
            View.NewGameRequested += RequestNewGame;
            View.ContinueGameRequested += ContinueGame;
            View.SettingsRequested += _coordinator.OpenSettings;
            View.CollectionRequested += OpenCollection;
        }

        // Include recoverable backups when deciding whether progress exists.
        private bool HasProfile() => _saves.CurrentProfile != null || _saves.ProfileExists();

        // Require explicit confirmation before replacing the single save.
        private void RequestNewGame()
        {
            if (HasProfile())
            {
                _coordinator.OpenConfirmation("Replace your save? All progress and lifetime stats will reset.",
                    "Replace save", () => _coordinator.RunGameAction(_flow.RestartGameAsync));
                return;
            }

            _coordinator.RunGameAction(_flow.StartNewGameAsync);
        }

        // Resume the existing profile in the harbor.
        private void ContinueGame() => _coordinator.RunGameAction(_flow.ContinueGameAsync);

        // Read stored cargo without starting a new game.
        private void OpenCollection()
        {
            try
            {
                if (_saves.CurrentProfile == null && _saves.ProfileExists())
                {
                    _saves.LoadProfile();
                }

                _coordinator.OpenCollection();
            }
            catch (Exception error)
            {
                _coordinator.ReportProfileError(error);
            }
        }

        // Stop accepting menu actions after leaving the scene.
        protected override void RemoveListeners()
        {
            View.NewGameRequested -= RequestNewGame;
            View.ContinueGameRequested -= ContinueGame;
            View.SettingsRequested -= _coordinator.OpenSettings;
            View.CollectionRequested -= OpenCollection;
        }
    }
}
