using System;
using DeadWater.Application.Scenes;
using DeadWater.Core.Events;
using DeadWater.Application.UI;
using UnityEngine.InputSystem;

namespace DeadWater.Application.Input
{
    public sealed class GameplayInput : IDisposable
    {
        private readonly UIManager _navigation;
        private readonly ISceneService _scenes;
        private readonly IEventManager _events;

        public InputActionMap Player { get; }

        // Keep Unity's UI map active while the scene controls the shared player map.
        public GameplayInput(UIManager navigation, ISceneService scenes, IEventManager events)
        {
            _navigation = navigation;
            _scenes = scenes;
            _events = events;

            var actions = InputSystem.actions;
            Player = actions.FindActionMap("Player", true);
            actions.FindActionMap("UI", true).Enable();
            _navigation.NavigationChanged += RefreshGameplayInput;
            _events.AddListener<SceneLoadStarted>(DisableGameplayInput);
            _events.AddListener<SceneLoadCompleted>(RestoreGameplayInput);
            _events.AddListener<SceneLoadFailed>(RecoverGameplayInput);
            RefreshGameplayInput();
        }

        // Allow gameplay only when neither a transition nor the foreground UI owns input.
        private void RefreshGameplayInput()
        {
            if (_scenes.IsLoading || _navigation.BlocksGameplayInput)
            {
                Player.Disable();
            }
            else
            {
                Player.Enable();
            }
        }

        // Stop input before the outgoing scene starts unloading.
        private void DisableGameplayInput(SceneLoadStarted message)
        {
            _navigation.RefreshInteraction();
            Player.Disable();
        }

        // Respect the destination screen after the transition finishes.
        private void RestoreGameplayInput(SceneLoadCompleted message)
        {
            _navigation.RefreshInteraction();
            RefreshGameplayInput();
        }

        // Restore the remaining scene's controls if loading fails.
        private void RecoverGameplayInput(SceneLoadFailed message)
        {
            _navigation.RefreshInteraction();
            RefreshGameplayInput();
        }

        // Detach the outgoing scene from global input and transition events.
        public void Dispose()
        {
            _navigation.NavigationChanged -= RefreshGameplayInput;
            _events.RemoveListener<SceneLoadStarted>(DisableGameplayInput);
            _events.RemoveListener<SceneLoadCompleted>(RestoreGameplayInput);
            _events.RemoveListener<SceneLoadFailed>(RecoverGameplayInput);
            Player.Disable();
        }
    }
}
