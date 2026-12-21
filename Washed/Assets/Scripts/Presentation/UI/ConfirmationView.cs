using System;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class ConfirmationView : ScreenView
    {
        private readonly Button _cancel;
        private readonly Button _confirm;

        public event Action CancelRequested
        {
            add => _cancel.clicked += value;
            remove => _cancel.clicked -= value;
        }

        public event Action ConfirmRequested
        {
            add => _confirm.clicked += value;
            remove => _confirm.clicked -= value;
        }

        // Bind the Confirmation layout to its user actions.
        public ConfirmationView(VisualElement root) : base(root)
        {
            _cancel = RequireElement<Button>("cancel");
            _confirm = RequireElement<Button>("confirm");
        }

        // Set the question and button label for the current action.
        public void SetPrompt(string question, string action)
        {
            RequireElement<Label>("question").text = question;
            _confirm.text = action;
        }
    }
}
