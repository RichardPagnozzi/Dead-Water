using System;
using DeadWater.Application.Audio;
using DeadWater.Application.Input;
using DeadWater.Application.Persistence;
using DeadWater.Application.UI;
using VContainer;
using VContainer.Unity;

namespace DeadWater.Application.Scenes
{
    public abstract class SceneScope : LifetimeScope
    {
        // Keep navigation and input subscriptions scoped to the current scene.
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<UIManager>(Lifetime.Scoped).WithParameter(transform);
            builder.Register<GameplayInput>(Lifetime.Scoped);
            builder.RegisterBuildCallback(InitializeSceneServices);
        }

        // Bind audio and gameplay controls to the scene's settings and initial screen.
        private void InitializeSceneServices(IObjectResolver resolver)
        {
            resolver.Resolve<AudioService>().UseSceneSettings(resolver.Resolve<ISaveService>());
            OpenInitialScreen(resolver.Resolve<UIManager>());
            resolver.Resolve<GameplayInput>();
        }

        // Let each scene choose its own starting screen even when launched directly.
        protected abstract void OpenInitialScreen(UIManager ui);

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
