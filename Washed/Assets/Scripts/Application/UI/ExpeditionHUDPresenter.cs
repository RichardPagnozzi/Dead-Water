using DeadWater.Gameplay.Expeditions;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class ExpeditionHUDPresenter : ScreenPresenter<ExpeditionHUDView>
    {
        private readonly SceneCoordinator _coordinator;
        private readonly GameFlow _flow;
        public override bool BlocksGameplayInput => false;

        // Connect the expedition HUD to the return prompt.
        public ExpeditionHUDPresenter(ExpeditionHUDView view, IUIService navigation, SceneCoordinator coordinator,
            GameFlow flow)
            : base(view, navigation)
        {
            _coordinator = coordinator;
            _flow = flow;
            View.ReturnRequested += ConfirmReturnToHarbor;
        }

        // Leave the expedition only after the player confirms the destination.
        private void ConfirmReturnToHarbor()
        {
            _coordinator.OpenConfirmation("Extract and return to harbor?", "Extract",
                () => _coordinator.RunGameAction(() => _flow.EndExpeditionAsync(ExpeditionOutcome.Extracted)));
        }

        // Disconnect the HUD before the next scene opens.
        protected override void RemoveListeners() => View.ReturnRequested -= ConfirmReturnToHarbor;
    }
}
