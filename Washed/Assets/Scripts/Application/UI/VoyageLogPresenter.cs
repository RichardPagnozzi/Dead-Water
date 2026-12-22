using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{
    [RequireComponent(typeof(VoyageLogView))]
    public sealed class VoyageLogPresenter : MonoBehaviour
    {
        private VoyageLogView _view;
        private UIManager _ui;
        private ISaveService _saves;

        // Receive external services before the prefab is enabled.
        [Inject]
        public void InitializePresenter(UIManager ui, ISaveService saves)
        {
            _ui = ui;
            _saves = saves;
        }

        // Connect the presenter to the current document controls.
        private void OnEnable()
        {
            _view = GetComponent<VoyageLogView>();
            var profile = _saves.CurrentProfile;
            var stats = profile?.Statistics;
            _view.SetStatistics(profile?.Experience ?? 0, stats?.EnemiesDefeated ?? 0,
                stats?.FishCaught ?? 0, stats?.HighestWave ?? 0);
            _view.BackRequestedByButton += _ui.GoBack;
        }

        // Release the log's back button when leaving the screen.
        private void OnDisable() => _view.BackRequestedByButton -= _ui.GoBack;
    }
}
