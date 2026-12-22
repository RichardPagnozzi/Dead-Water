using System;
using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{
    [RequireComponent(typeof(ConfirmationView))]
    public sealed class ConfirmationPresenter : MonoBehaviour
    {
        private ConfirmationView _view;
        private UIManager _ui;
        private Action _confirmed;

        // Receive external services before the prefab is enabled.
        [Inject]
        public void InitializePresenter(UIManager ui)
        {
            _ui = ui;
        }

        // Connect the presenter to the current document controls.
        private void OnEnable()
        {
            _view = GetComponent<ConfirmationView>();
            _view.CancelRequested += _ui.GoBack;
            _view.ConfirmRequested += ConfirmAction;
        }

        // Supply the question and callback only when a new dialog opens.
        public static void ShowConfirmation(UIManager ui, string question, string action, Action confirmed)
        {
            var dialog = ui.OpenModal("Confirmation");
            if (dialog != null)
            {
                dialog.GetComponent<ConfirmationPresenter>().SetPrompt(question, action, confirmed);
            }
        }

        // Configure the prompt after the prefab is active.
        public void SetPrompt(string question, string action, Action confirmed)
        {
            _view.SetPrompt(question, action);
            _confirmed = confirmed;
        }

        // Restore input before invoking code that may change scenes.
        private void ConfirmAction()
        {
            _ui.GoBack();
            _confirmed();
        }

        // Detach both dialog actions when the modal closes.
        private void OnDisable()
        {
            _view.CancelRequested -= _ui.GoBack;
            _view.ConfirmRequested -= ConfirmAction;
        }
    }
}
