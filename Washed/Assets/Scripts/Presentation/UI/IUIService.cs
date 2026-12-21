using System;

namespace DeadWater.Presentation.UI
{
    public interface IUIService
    {
        bool HasModal { get; }
        bool BlocksGameplayInput { get; }
        event Action NavigationChanged;

        // Create a screen only if it is absent from the current navigation history.
        bool OpenScreen<T>(Func<T> createPresenter) where T : class, IScreenPresenter;

        // Block the underlying screen until the dialog closes.
        bool OpenModal<T>(Func<T> createPresenter) where T : class, IScreenPresenter;

        // Dismiss the dialog or return to the previous screen.
        bool GoBack();
    }
}
