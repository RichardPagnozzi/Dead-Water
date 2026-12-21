using System;
using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class MainMenuPresenter : ScreenPresenter<MainMenuView>
    {
        private readonly SceneCoordinator _coordinator;
        private readonly ISaveService _saves;

        // Offer a first launch or continuation without exposing destructive profile actions.
        public MainMenuPresenter(MainMenuView view, IUIService navigation, SceneCoordinator coordinator, ISaveService saves)
            : base(view, navigation)
        {
            _coordinator = coordinator;
            _saves = saves;
            View.SetPlayLabel(saves.CurrentProfile != null || saves.ProfileExists() ? "Continue" : "Start game");
            View.PlayRequested += EnterHarbor;
            View.LogRequested += OpenVoyageLog;
        }

        // Create a real profile only when the player explicitly starts a new game.
        private void EnterHarbor()
        {
            if (TryLoadProfile(true))
            {
                _coordinator.NavigateToScene(SceneId.Harbor);
            }
        }

        // Allow an empty log on first launch without writing a save.
        private void OpenVoyageLog()
        {
            if (TryLoadProfile(false))
            {
                _coordinator.OpenVoyageLog();
            }
        }

        // Reuse live progress and refuse to replace an unreadable profile.
        private bool TryLoadProfile(bool createIfMissing)
        {
            try
            {
                if (_saves.CurrentProfile == null)
                {
                    if (_saves.ProfileExists())
                    {
                        _saves.LoadProfile();
                    }
                    else if (createIfMissing)
                    {
                        _saves.CreateProfile();
                    }
                }

                return true;
            }
            catch (Exception error)
            {
                _coordinator.ReportProfileError(error);
                return false;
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
