using DeadWater.Application.UI;

namespace DeadWater.Application.Scenes
{
    public sealed class HarborScope : SceneScope
    {
        // Display the Harbor interface when the scene scope is built.
        protected override void OpenInitialScreen(SceneCoordinator coordinator) => coordinator.OpenHarbor();
    }
}
