using System;
using VContainer.Unity;

namespace DeadWater.Application.Scenes
{
    public abstract class SceneScope : LifetimeScope
    {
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
