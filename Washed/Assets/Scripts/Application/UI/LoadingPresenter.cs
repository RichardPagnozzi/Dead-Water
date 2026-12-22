using DeadWater.Application.Scenes;
using DeadWater.Core.Events;
using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{
    [RequireComponent(typeof(LoadingView))]
    public sealed class LoadingPresenter : MonoBehaviour
    {
        private LoadingView _view;
        private ISceneService _scenes;
        private IEventManager _events;

        // Receive external services before the prefab is enabled.
        [Inject]
        public void InitializePresenter(ISceneService scenes, IEventManager events)
        {
            _scenes = scenes;
            _events = events;
        }

        // Connect the presenter to the current document controls.
        private void OnEnable()
        {
            _view = GetComponent<LoadingView>();
            _events.AddListener<SceneLoadStarted>(ShowLoadingOverlay);
            _events.AddListener<SceneLoadCompleted>(FinishLoading);
            _events.AddListener<SceneLoadFailed>(CancelLoading);
        }

        // Update progress only during an active scene transition.
        private void Update()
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
        private void OnDisable()
        {
            _events.RemoveListener<SceneLoadStarted>(ShowLoadingOverlay);
            _events.RemoveListener<SceneLoadCompleted>(FinishLoading);
            _events.RemoveListener<SceneLoadFailed>(CancelLoading);
        }
    }
}
