using System;
using System.Threading.Tasks;

namespace DeadWater.Application.Scenes
{
    public interface ISceneLoader
    {
        SceneId? ActiveScene { get; }

        // Replace the scene and report normalized progress on the main thread.
        Task LoadSceneAsync(SceneId destination, Action<float> reportProgress);
    }
}
