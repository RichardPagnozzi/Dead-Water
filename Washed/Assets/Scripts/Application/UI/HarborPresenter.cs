using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class HarborPresenter : ScreenPresenter<HarborView>
    {
        private readonly SceneCoordinator _coordinator;

        // Display banked currency and connect the harbor destinations.
        public HarborPresenter(HarborView view, IUIService navigation, SceneCoordinator coordinator, ISaveService saves)
            : base(view, navigation)
        {
            _coordinator = coordinator;
            View.SetBalance(saves.CurrentProfile?.Money ?? 0);
            View.DepartRequested += StartExpedition;
            View.LogRequested += coordinator.OpenVoyageLog;
            View.MenuRequested += ReturnToMenu;
        }

        // Enter the expedition scene without simulating a gameplay outcome.
        private void StartExpedition() => _coordinator.NavigateToScene(SceneId.Expedition);

        // Keep the current profile in memory when returning to the menu.
        private void ReturnToMenu() => _coordinator.NavigateToScene(SceneId.MainMenu);

        // Release all harbor button subscriptions.
        protected override void RemoveListeners()
        {
            View.DepartRequested -= StartExpedition;
            View.LogRequested -= _coordinator.OpenVoyageLog;
            View.MenuRequested -= ReturnToMenu;
        }
    }
}
