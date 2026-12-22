using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class CollectionPresenter : ScreenPresenter<CollectionView>
    {
        // Show the active profile's cargo without creating a profile.
        public CollectionPresenter(CollectionView view, IUIService navigation, PlayerProfile profile)
            : base(view, navigation)
        {
            View.ShowCargo(profile?.StoredCargo);
            View.BackButtonRequested += GoBack;
        }

        // Release the back button when leaving the collection.
        protected override void RemoveListeners() => View.BackButtonRequested -= GoBack;
    }
}
