using System;

namespace DeadWater.Presentation.UI
{
    public interface IScreenPresenter : IDisposable
    {
        bool BlocksGameplayInput { get; }

        // Hide a previous screen or keep it visible but inactive behind a dialog.
        void SetScreenState(bool visible, bool interactive);
    }
}
