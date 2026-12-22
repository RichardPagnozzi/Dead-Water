using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class LoadingView : MonoBehaviour
    {
        private VisualElement _overlay;
        private Label _destination;
        private ProgressBar _progress;

        // Keep the loading overlay mounted across scene changes.
        private void OnEnable()
        {
            _overlay = GetComponent<UIDocument>().rootVisualElement;
            _destination = _overlay.Q<Label>("destination");
            _progress = _overlay.Q<ProgressBar>("progress");
            HideOverlay();
        }

        // Block input until the next scene has initialized.
        public void ShowOverlay(string destination)
        {
            _destination.text = destination;
            _progress.value = 0;
            _overlay.style.display = DisplayStyle.Flex;
        }

        // Convert normalized scene progress to the progress bar's percentage scale.
        public void SetProgress(float progress) => _progress.value = progress * 100f;

        // Restore interaction after success or failure.
        public void HideOverlay()
        {
            _overlay.style.display = DisplayStyle.None;
        }
    }
}
