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

        // Offer a first launch or continuation without exposing destructive profile actions.
        public MainMenuPresenter(MainMenuView view, IUIService navigation, SceneCoordinator coordinator,
            ISaveService saves, GameFlow flow)
            : base(view, navigation)
        {
            _coordinator = coordinator;
            _saves = saves;
            _flow = flow;
            View.SetPlayLabel(saves.CurrentProfile != null || saves.ProfileExists() ? "Continue" : "Start game");
            View.PlayRequested += EnterHarbor;
            View.LogRequested += OpenVoyageLog;
        }

        // Create a real profile only when the player explicitly starts a new game.
        private void EnterHarbor()
        {
            _coordinator.RunGameAction(() => _saves.CurrentProfile != null || _saves.ProfileExists()
                ? _flow.ContinueGameAsync()
                : _flow.StartNewGameAsync());
        }

        // Allow an empty log on first launch without writing a save.
        private void OpenVoyageLog()
        {
            try
            {
                if (_saves.CurrentProfile == null && _saves.ProfileExists())
                {
                    _saves.LoadProfile();
                }

                _coordinator.OpenVoyageLog();
            }
            catch (Exception error)
            {
                _coordinator.ReportProfileError(error);
            }
        }

        // Stop accepting menu actions after leaving the scene.
        protected override void RemoveListeners()
        {
            View.PlayRequested -= EnterHarbor;
            View.LogRequested -= OpenVoyageLog;
        }
    }
}
