using System;
using System.IO;
using DeadWater.Application.Persistence;
using DeadWater.Application.UI;
using VContainer;

namespace DeadWater.Application.Scenes
{
    public sealed class SandboxScope : SceneScope
    {
        public string SaveDirectory { get; private set; }

        // Give each sandbox session a fresh profile using the production save pipeline.
        protected override void Configure(IContainerBuilder builder)
        {
            SaveDirectory = Path.GetFullPath(Path.Combine("Temp", "DeadWaterSandbox", Guid.NewGuid().ToString("N")));
            var saves = new SaveService(SaveDirectory);
            saves.CreateProfile();
            builder.RegisterInstance<ISaveService>(saves);
            base.Configure(builder);
        }

        // Leave the sandbox clear for testing directly in the scene.
        protected override void OpenInitialScreen(SceneCoordinator coordinator) { }
    }
}
