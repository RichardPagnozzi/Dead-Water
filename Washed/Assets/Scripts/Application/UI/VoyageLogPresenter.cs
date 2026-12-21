using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class VoyageLogPresenter : ScreenPresenter<VoyageLogView>
    {
        // Read a snapshot of lifetime totals without modifying the profile.
        public VoyageLogPresenter(VoyageLogView view, IUIService navigation, ISaveService saves)
            : base(view, navigation)
        {
            var profile = saves.CurrentProfile;
            var stats = profile?.Statistics;
            View.SetStatistics(profile?.Experience ?? 0, stats?.EnemiesDefeated ?? 0,
                stats?.FishCaught ?? 0, stats?.HighestWave ?? 0);
            View.BackRequestedByButton += GoBack;
        }

        // Release the log's back button when leaving the screen.
        protected override void RemoveListeners() => View.BackRequestedByButton -= GoBack;
    }
}
