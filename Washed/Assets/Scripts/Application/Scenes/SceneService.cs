using System;
using System.Threading.Tasks;
using DeadWater.Core.Events;

namespace DeadWater.Application.Scenes
{
    public sealed class SceneService : ISceneService
    {
        private readonly ISceneLoader _loader;
        private readonly IEventManager _events;

        public SceneId? CurrentScene => _loader.ActiveScene;
        public bool IsLoading { get; private set; }
        public float LoadProgress { get; private set; }

        // Coordinate transitions independently of Unity's scene loading API.
        public SceneService(ISceneLoader loader, IEventManager events)
        {
            _loader = loader;
            _events = events;
        }

        // Reject overlapping requests and publish the outcome after releasing the transition lock.
        public async Task LoadSceneAsync(SceneId destination)
        {
            if (IsLoading)
            {
                throw new InvalidOperationException("A scene transition is already in progress.");
            }

            if (!Enum.IsDefined(typeof(SceneId), destination))
            {
                throw new ArgumentOutOfRangeException(nameof(destination));
            }

            if (CurrentScene == destination)
            {
                return;
            }

            IsLoading = true;
            LoadProgress = 0f;
            try
            {
                _events.Invoke(new SceneLoadStarted(destination));
                await _loader.LoadSceneAsync(destination, progress => LoadProgress = progress);
            }
            catch (Exception error)
            {
                IsLoading = false;
                LoadProgress = 0f;
                _events.Invoke(new SceneLoadFailed(destination, error));
                throw;
            }

            IsLoading = false;
            LoadProgress = 1f;
            _events.Invoke(new SceneLoadCompleted(destination));
        }
    }
}
