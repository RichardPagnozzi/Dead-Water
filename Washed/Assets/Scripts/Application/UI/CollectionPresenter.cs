using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{
    [RequireComponent(typeof(CollectionView))]
    public sealed class CollectionPresenter : MonoBehaviour
    {
        private CollectionView _view;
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
            _view = GetComponent<CollectionView>();
            _view.ShowCargo(_saves.CurrentProfile?.StoredCargo);
            _view.BackButtonRequested += _ui.GoBack;
        }

        // Release the back button when leaving the collection.
        private void OnDisable() => _view.BackButtonRequested -= _ui.GoBack;
    }
}
