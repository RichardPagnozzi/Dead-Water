using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class LoadingView
    {
        private readonly UIRoot _root;
        private readonly VisualElement _overlay;
        private readonly Label _destination;
        private readonly ProgressBar _progress;

        // Keep the loading overlay mounted across scene changes.
        public LoadingView(UIRoot root)
        {
            _root = root;
            _overlay = root.CreateView("Loading", UILayer.Overlay);
            _destination = _overlay.Q<Label>("destination");
            _progress = _overlay.Q<ProgressBar>("progress");
            HideOverlay();
        }

        // Block input until the next scene has initialized.
        public void ShowOverlay(string destination)
        {
            _destination.text = destination;
            _progress.value = 0;
            _root.SetInputBlocked(true);
            _overlay.style.display = DisplayStyle.Flex;
        }

        // Convert normalized scene progress to the progress bar's percentage scale.
        public void SetProgress(float progress) => _progress.value = progress * 100f;

        // Restore interaction after success or failure.
        public void HideOverlay()
        {
            _overlay.style.display = DisplayStyle.None;
            _root.SetInputBlocked(false);
        }
    }
}
