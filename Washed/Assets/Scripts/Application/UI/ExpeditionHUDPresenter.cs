using DeadWater.Application.Scenes;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class ExpeditionHUDPresenter : ScreenPresenter<ExpeditionHUDView>
    {
        private readonly SceneCoordinator _coordinator;
        public override bool BlocksGameplayInput => false;

        // Connect the expedition HUD to the return prompt.
        public ExpeditionHUDPresenter(ExpeditionHUDView view, IUIService navigation, SceneCoordinator coordinator)
            : base(view, navigation)
        {
            _coordinator = coordinator;
            View.ReturnRequested += ConfirmReturnToHarbor;
        }

        // Leave the expedition only after the player confirms the destination.
        private void ConfirmReturnToHarbor()
        {
            _coordinator.OpenConfirmation("Return to harbor?", "Return", () => _coordinator.NavigateToScene(SceneId.Harbor));
        }

        // Disconnect the HUD before the next scene opens.
        protected override void RemoveListeners() => View.ReturnRequested -= ConfirmReturnToHarbor;
    }
}
