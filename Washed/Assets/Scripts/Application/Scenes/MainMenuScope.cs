using DeadWater.Application.UI;

namespace DeadWater.Application.Scenes
{
    public sealed class MainMenuScope : SceneScope
    {
        // Display the MainMenu interface when the scene scope is built.
        protected override void OpenInitialScreen(SceneCoordinator coordinator) => coordinator.OpenMainMenu();
    }
}
