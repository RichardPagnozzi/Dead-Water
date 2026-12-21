using System;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public abstract class ScreenView
    {
        private readonly VisualElement _root;

        public event Action BackRequested;

        // Route keyboard and controller cancellation through the same back action.
        protected ScreenView(VisualElement root)
        {
            _root = root;
            _root.RegisterCallback<NavigationCancelEvent>(OnNavigationCancelled);
        }

        // Report missing UXML controls at the point where a view binds them.
        protected T RequireElement<T>(string name) where T : VisualElement
        {
            return _root.Q<T>(name) ?? throw new InvalidOperationException($"Missing '{name}' in {_root.name}.");
        }

        // Restore focus when screen navigation or a dialog returns control.
        public void SetScreenState(bool visible, bool interactive)
        {
            _root.style.display = visible ? DisplayStyle.Flex : DisplayStyle.None;
            _root.SetEnabled(interactive);
            if (interactive)
            {
                _root.schedule.Execute(() => _root.Q<Button>()?.Focus());
            }
        }

        // Disconnect the screen from the persistent document.
        public void RemoveView()
        {
            _root.UnregisterCallback<NavigationCancelEvent>(OnNavigationCancelled);
            _root.RemoveFromHierarchy();
        }

        // Consume cancellation only when the current view owns focus.
        private void OnNavigationCancelled(NavigationCancelEvent cancellation)
        {
            cancellation.StopPropagation();
            BackRequested?.Invoke();
        }
    }
}
