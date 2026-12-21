using System.Threading.Tasks;

namespace DeadWater.Application.Scenes
{
    public interface ISceneService
    {
        // Prototype scenes outside the build list have no production ID.
        SceneId? CurrentScene { get; }
        bool IsLoading { get; }
        float LoadProgress { get; }

        // Replace the active scene and wait for its dependency scope to initialize.
        Task LoadSceneAsync(SceneId destination);
    }
}
