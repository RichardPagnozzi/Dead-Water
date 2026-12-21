using DeadWater.Application.Persistence;
using DeadWater.Gameplay.Expeditions;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class HarborPresenter : ScreenPresenter<HarborView>
    {
        private readonly SceneCoordinator _coordinator;
        private readonly GameFlow _flow;

        // Display banked currency and connect the harbor destinations.
        public HarborPresenter(HarborView view, IUIService navigation, SceneCoordinator coordinator, ISaveService saves, GameFlow flow) : base(view, navigation)
        {
            _coordinator = coordinator;
            _flow = flow;
            View.SetBalance(saves.CurrentProfile?.Money ?? 0);
            View.DepartRequested += StartExpedition;
            View.LogRequested += coordinator.OpenVoyageLog;
            View.MenuRequested += ReturnToMenu;
        }

        // Use default selections until the harbor has map and loadout controls.
        private void StartExpedition() => _coordinator.RunGameAction(() => _flow.StartExpeditionAsync(new ExpeditionSettings()));

        // Keep the current profile in memory when returning to the menu.
        private void ReturnToMenu() => _coordinator.RunGameAction(_flow.ReturnToMainMenuAsync);

        // Release all harbor button subscriptions.
        protected override void RemoveListeners()
        {
            View.DepartRequested -= StartExpedition;
            View.LogRequested -= _coordinator.OpenVoyageLog;
            View.MenuRequested -= ReturnToMenu;
        }
    }
}
