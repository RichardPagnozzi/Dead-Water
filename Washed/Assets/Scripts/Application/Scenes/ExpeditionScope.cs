using DeadWater.Application.UI;

namespace DeadWater.Application.Scenes
{
    public sealed class ExpeditionScope : SceneScope
    {
        // Display the Expedition interface when the scene scope is built.
        protected override void OpenInitialScreen(SceneCoordinator coordinator) => coordinator.OpenExpeditionHUD();
    }
}
