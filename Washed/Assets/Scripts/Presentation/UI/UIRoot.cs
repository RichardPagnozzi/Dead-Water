using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public enum UILayer
    {
        Hud,
        Screen,
        Modal,
        Notification,
        Overlay
    }

    public sealed class UIRoot
    {
        private readonly UIDatabase _database;
        private readonly VisualElement _root;
        private readonly Label _notification;
        private IVisualElementScheduledItem _dismissNotification;

        // Create one persistent document and stack its layers in rendering order.
        public UIRoot(Transform parent, UIDatabase database)
        {
            _database = database;
            var host = new GameObject("Dead Water UI");
            host.SetActive(false);
            host.transform.SetParent(parent, false);
            var document = host.AddComponent<UIDocument>();
            document.panelSettings = database.PanelSettings;
            host.SetActive(true);
            _root = document.rootVisualElement;
            _root.pickingMode = PickingMode.Ignore;
            foreach (UILayer layer in Enum.GetValues(typeof(UILayer)))
            {
                var container = new VisualElement { name = layer.ToString(), pickingMode = PickingMode.Ignore };
                container.StretchToParentSize();
                _root.Add(container);
            }

            _notification = CreateView("Notification", UILayer.Notification).Q<Label>("message");
            _notification.style.display = DisplayStyle.None;
        }

        // Mount a fresh layout without intercepting clicks outside its controls.
        public VisualElement CreateView(string layoutName, UILayer layer)
        {
            var view = _database.GetLayout(layoutName).CloneTree();
            view.name = layoutName;
            view.pickingMode = PickingMode.Ignore;
            view.StretchToParentSize();
            _root.Q(layer.ToString()).Add(view);
            return view;
        }

        // Suppress keyboard and pointer interaction beneath the loading overlay.
        public void SetInputBlocked(bool blocked)
        {
            _root.Q(nameof(UILayer.Hud)).SetEnabled(!blocked);
            _root.Q(nameof(UILayer.Screen)).SetEnabled(!blocked);
            _root.Q(nameof(UILayer.Modal)).SetEnabled(!blocked);
        }

        // Replace the previous message and restart its dismissal timer.
        public void ShowNotification(string message)
        {
            _dismissNotification?.Pause();
            _notification.text = message;
            _notification.style.display = DisplayStyle.Flex;
            _dismissNotification = _notification.schedule.Execute(
                () => _notification.style.display = DisplayStyle.None).StartingIn(4500);
        }
    }
}
