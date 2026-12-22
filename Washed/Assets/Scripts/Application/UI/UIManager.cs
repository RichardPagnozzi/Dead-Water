using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DeadWater.Application.Scenes;
using DeadWater.Presentation.UI;
using UnityEngine;
using UnityEngine.UIElements;
using VContainer;
using VContainer.Unity;

namespace DeadWater.Application.UI
{
    public sealed class UIManager
    {
        private readonly IObjectResolver _resolver;
        private readonly Transform _parent;
        private readonly ISceneService _scenes;
        private readonly Stack<UIDocument> _screens = new();
        private UIDocument _modal;
        private UIDocument _hud;
        private NotificationView _notification;

        public event Action NavigationChanged;
        public bool BlocksGameplayInput => _modal != null || (_screens.Count > 0 && _screens.Peek() != _hud);

        // Parent every scene screen to its scope so Unity owns cleanup on unload.
        public UIManager(IObjectResolver resolver, Transform parent, ISceneService scenes)
        {
            _resolver = resolver;
            _parent = parent;
            _scenes = scenes;
        }

        // Hide the previous document without losing its controls or unsaved edits.
        public void Show(string name, bool isHud = false)
        {
            if (_modal != null || _screens.Any(screen => screen.name == name))
            {
                return;
            }

            var document = CreateDocument(name, 0);
            if (_screens.Count > 0)
            {
                _screens.Peek().rootVisualElement.style.display = DisplayStyle.None;
            }

            if (isHud)
            {
                _hud = document;
            }

            _screens.Push(document);
            RefreshInteraction();
            NavigationChanged?.Invoke();
        }

        // Keep the screen visible behind a single blocking dialog.
        public GameObject OpenModal(string name)
        {
            if (_screens.Count == 0 || _modal != null || _scenes.IsLoading)
            {
                return null;
            }

            _modal = CreateDocument(name, 100);
            RefreshInteraction();
            NavigationChanged?.Invoke();
            return _modal.gameObject;
        }

        // Close a dialog or secondary screen while preserving the scene's first screen.
        public void GoBack()
        {
            if (_scenes.IsLoading || (_modal == null && _screens.Count < 2))
            {
                return;
            }

            var closing = _modal != null ? _modal : _screens.Pop();
            _modal = null;
            closing.gameObject.SetActive(false);
            UnityEngine.Object.Destroy(closing.gameObject);
            _screens.Peek().rootVisualElement.style.display = DisplayStyle.Flex;
            RefreshInteraction();
            NavigationChanged?.Invoke();
        }

        // Give only the foreground document focus after navigation or a scene transition.
        public void RefreshInteraction()
        {
            if (_screens.Count == 0)
            {
                return;
            }

            var screen = _screens.Peek().rootVisualElement;
            screen.SetEnabled(!_scenes.IsLoading && _modal == null);
            var foreground = _modal != null ? _modal.rootVisualElement : screen;
            foreground.SetEnabled(!_scenes.IsLoading);
            if (!_scenes.IsLoading)
            {
                foreground.schedule.Execute(() => foreground.Q<Button>()?.Focus());
            }
        }

        // Instantiate through the scene container before Unity invokes the component callbacks.
        private UIDocument CreateDocument(string name, int order)
        {
            var prefab = Resources.Load<GameObject>($"DeadWater/UI/{name}");
            if (prefab == null || !prefab.TryGetComponent<UIDocument>(out var source) ||
                source.panelSettings == null || source.visualTreeAsset == null)
            {
                throw new InvalidOperationException($"Check the UI prefab and document at Resources/DeadWater/UI/{name}.");
            }

            var instance = _resolver.Instantiate(prefab, _parent);
            instance.name = name;
            var document = instance.GetComponent<UIDocument>();
            document.sortingOrder = order;
            document.rootVisualElement.pickingMode = PickingMode.Ignore;
            document.rootVisualElement.RegisterCallback<NavigationCancelEvent>(HandleCancel);
            return document;
        }

        // Route keyboard and controller cancel through the same path as the back buttons.
        private void HandleCancel(NavigationCancelEvent cancellation)
        {
            cancellation.StopPropagation();
            GoBack();
        }

        // Report asynchronous action failures without leaving an unobserved task.
        public async void RunGameAction(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (Exception error)
            {
                ReportError(error, "Could not complete the action. Check the Console and try again.");
            }
        }

        // Reuse a noninteractive notification above the current screen.
        public void ReportError(Exception error, string message)
        {
            Debug.LogException(error);
            if (_parent == null)
            {
                return;
            }

            if (_notification == null)
            {
                _notification = CreateDocument("Notification", 200).GetComponent<NotificationView>();
            }

            _notification.ShowMessage(message);
        }
    }
}
