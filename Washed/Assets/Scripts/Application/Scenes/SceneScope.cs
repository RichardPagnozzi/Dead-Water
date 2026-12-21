using System;
using DeadWater.Application.UI;
using DeadWater.Presentation.UI;
using VContainer;
using VContainer.Unity;

namespace DeadWater.Application.Scenes
{
    public abstract class SceneScope : LifetimeScope
    {
        // Dispose the entire navigation history with this scene's container.
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<UIService>(Lifetime.Scoped).As<IUIService>();
            builder.Register<SceneCoordinator>(Lifetime.Scoped);
            builder.RegisterBuildCallback(resolver => OpenInitialScreen(resolver.Resolve<SceneCoordinator>()));
        }

        // Let each scene choose its own starting screen even when launched directly.
        protected abstract void OpenInitialScreen(SceneCoordinator coordinator);

        // Attach directly opened scenes and runtime transitions to the same persistent root.
        protected override LifetimeScope FindParent()
        {
            var root = FindAnyObjectByType<ApplicationLifetimeScope>();
            if (root == null)
            {
                throw new InvalidOperationException($"Missing application scope for {gameObject.scene.name}.");
            }

            return root;
        }
    }
}
