using System;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class ConfirmationPresenter : ScreenPresenter<ConfirmationView>
    {
        private readonly Action _confirmed;

        // Route cancellation and confirmation through the same modal lifetime.
        public ConfirmationPresenter(ConfirmationView view, IUIService navigation,
            string question, string action, Action confirmed) : base(view, navigation)
        {
            _confirmed = confirmed;
            View.SetPrompt(question, action);
            View.CancelRequested += GoBack;
            View.ConfirmRequested += ConfirmAction;
        }

        // Restore input before invoking code that may change scenes.
        private void ConfirmAction()
        {
            GoBack();
            _confirmed();
        }

        // Detach both dialog actions when the modal closes.
        protected override void RemoveListeners()
        {
            View.CancelRequested -= GoBack;
            View.ConfirmRequested -= ConfirmAction;
        }
    }
}
