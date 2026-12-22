using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    public sealed class NotificationView : MonoBehaviour
    {
        private IVisualElementScheduledItem _dismissal;

        // Replace any earlier message and restart the dismissal timer.
        public void ShowMessage(string message)
        {
            var label = GetComponent<UIDocument>().rootVisualElement.Q<Label>("message");
            _dismissal?.Pause();
            label.text = message;
            label.style.display = DisplayStyle.Flex;
            _dismissal = label.schedule.Execute(() => label.style.display = DisplayStyle.None).StartingIn(4500);
        }
    }
}
