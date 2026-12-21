using System;
using DeadWater.Application.Scenes;
using DeadWater.Core.Events;
using DeadWater.Presentation.UI;
using VContainer.Unity;

namespace DeadWater.Application.UI
{
    public sealed class LoadingPresenter : ITickable, IDisposable
    {
        private readonly LoadingView _view;
        private readonly ISceneService _scenes;
        private readonly IEventManager _events;

        // Observe scene transitions independently of the outgoing scene's presenters.
        public LoadingPresenter(LoadingView view, ISceneService scenes, IEventManager events)
        {
            _view = view;
            _scenes = scenes;
            _events = events;
            events.AddListener<SceneLoadStarted>(ShowLoadingOverlay);
            events.AddListener<SceneLoadCompleted>(FinishLoading);
            events.AddListener<SceneLoadFailed>(CancelLoading);
        }

        // Update progress only during an active scene transition.
        void ITickable.Tick()
        {
            if (_scenes.IsLoading)
            {
                _view.SetProgress(_scenes.LoadProgress);
            }
        }

        // Translate internal scene IDs into player-facing labels.
        private void ShowLoadingOverlay(SceneLoadStarted message)
        {
            _view.ShowOverlay(message.Destination == SceneId.MainMenu ? "Main menu" : message.Destination.ToString());
        }

        // Give the new scene control of input.
        private void FinishLoading(SceneLoadCompleted message) => _view.HideOverlay();

        // Restore input when Unity cannot load the destination.
        private void CancelLoading(SceneLoadFailed message) => _view.HideOverlay();

        // Release the application-level transition listeners at shutdown.
        public void Dispose()
        {
            _events.RemoveListener<SceneLoadStarted>(ShowLoadingOverlay);
            _events.RemoveListener<SceneLoadCompleted>(FinishLoading);
            _events.RemoveListener<SceneLoadFailed>(CancelLoading);
        }
    }
}
