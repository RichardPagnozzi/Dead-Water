using DeadWater.Application.Persistence;
using DeadWater.Gameplay.Expeditions;
using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{
    [RequireComponent(typeof(HarborView))]
    public sealed class HarborPresenter : MonoBehaviour
    {
        private HarborView _view;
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
            _view = GetComponent<HarborView>();
            _view.SetBalance(_saves.CurrentProfile?.Money ?? 0);
            _view.DepartRequested += StartExpedition;
            _view.LogRequested += OpenVoyageLog;
            _view.MenuRequested += ReturnToMenu;
        }

        // Open the lifetime totals above the harbor.
        private void OpenVoyageLog() => _ui.Show("VoyageLog");

        // Use default selections until the harbor has map and loadout controls.
        private void StartExpedition() => _ui.RunGameAction(() => _flow.StartExpeditionAsync(new ExpeditionSettings()));

        // Keep the current profile in memory when returning to the menu.
        private void ReturnToMenu() => _ui.RunGameAction(_flow.ReturnToMainMenuAsync);

        // Release all harbor button subscriptions.
        private void OnDisable()
        {
            _view.DepartRequested -= StartExpedition;
            _view.LogRequested -= OpenVoyageLog;
            _view.MenuRequested -= ReturnToMenu;
        }
    }
}
