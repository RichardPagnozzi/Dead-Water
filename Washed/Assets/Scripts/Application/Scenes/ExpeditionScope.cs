using DeadWater.Application.UI;
using DeadWater.Gameplay.Expeditions;
using VContainer;

namespace DeadWater.Application.Scenes
{
    public sealed class ExpeditionScope : SceneScope
    {
        // Provide a temporary session when the editor opens the expedition scene directly.
        protected override void Configure(IContainerBuilder builder)
        {
            ExpeditionSession session = Parent.Container.Resolve<GameFlow>().CurrentExpedition;
            if (session == null)
            {
                session = new ExpeditionSession(new ExpeditionSettings());
                session.StartTimer();
            }

            builder.RegisterInstance(session);
            base.Configure(builder);
        }

        // Display the Expedition interface when the scene scope is built.
        protected override void OpenInitialScreen(SceneCoordinator coordinator) => coordinator.OpenExpeditionHUD();
    }
}
