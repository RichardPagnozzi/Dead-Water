using System;

namespace DeadWater.Application.Scenes
{
    public readonly struct SceneLoadStarted
    {
        public SceneId Destination { get; }

        // Identify the requested destination before unloading the previous scene.
        public SceneLoadStarted(SceneId destination) => Destination = destination;
    }

    public readonly struct SceneLoadCompleted
    {
        public SceneId Destination { get; }

        // Identify the scene whose scope is now ready.
        public SceneLoadCompleted(SceneId destination) => Destination = destination;
    }

    public readonly struct SceneLoadFailed
    {
        public SceneId Destination { get; }
        public Exception Error { get; }

        // Preserve the original error for diagnostics and recovery UI.
        public SceneLoadFailed(SceneId destination, Exception error)
        {
            Destination = destination;
            Error = error;
        }
    }
}
