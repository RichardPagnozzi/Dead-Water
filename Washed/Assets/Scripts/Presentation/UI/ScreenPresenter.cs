using System;

namespace DeadWater.Presentation.UI
{
    public abstract class ScreenPresenter<TView> : IScreenPresenter where TView : ScreenView
    {
        private bool _disposed;
        protected TView View { get; }
        protected IUIService Navigation { get; }
        public virtual bool BlocksGameplayInput => true;

        // Connect the view's cancel action to scene navigation.
        protected ScreenPresenter(TView view, IUIService navigation)
        {
            View = view;
            Navigation = navigation;
            View.BackRequested += GoBack;
        }

        // Forward navigation state to the associated view.
        public void SetScreenState(bool visible, bool interactive) => View.SetScreenState(visible, interactive);

        // Restore the screen below the current one.
        protected void GoBack() => Navigation.GoBack();

        // Release screen-specific subscriptions before detaching the view.
        protected abstract void RemoveListeners();

        // Detach all callbacks and remove the layout exactly once.
        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            View.BackRequested -= GoBack;
            RemoveListeners();
            View.RemoveView();
        }
    }
}
