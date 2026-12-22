using DeadWater.Gameplay.Expeditions;
using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{
    [RequireComponent(typeof(ExpeditionHUDView))]
    public sealed class ExpeditionHUDPresenter : MonoBehaviour
    {
        private ExpeditionHUDView _view;
        private UIManager _ui;
        private GameFlow _flow;

        // Receive external services before the prefab is enabled.
        [Inject]
        public void InitializePresenter(UIManager ui, GameFlow flow)
        {
            _ui = ui;
            _flow = flow;
        }

        // Connect the presenter to the current document controls.
        private void OnEnable()
        {
            _view = GetComponent<ExpeditionHUDView>();
            _view.ReturnRequested += ConfirmReturnToHarbor;
        }

        // Leave the expedition only after the player confirms the destination.
        private void ConfirmReturnToHarbor()
        {
            ConfirmationPresenter.ShowConfirmation(_ui, "Extract and return to harbor?", "Extract",
                () => _ui.RunGameAction(() => _flow.EndExpeditionAsync(ExpeditionOutcome.Extracted)));
        }

        // Disconnect the HUD before the next scene opens.
        private void OnDisable() => _view.ReturnRequested -= ConfirmReturnToHarbor;
    }
}
