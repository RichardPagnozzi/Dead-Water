using System;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class MainMenuView : ScreenView
    {
        private readonly Button _play;
        private readonly Button _log;

        public event Action PlayRequested
        {
            add => _play.clicked += value;
            remove => _play.clicked -= value;
        }

        public event Action LogRequested
        {
            add => _log.clicked += value;
            remove => _log.clicked -= value;
        }

        // Bind the MainMenu layout to its user actions.
        public MainMenuView(VisualElement root) : base(root)
        {
            _play = RequireElement<Button>("play");
            _log = RequireElement<Button>("log");
        }

        // Label the primary action according to the single profile's availability.
        public void SetPlayLabel(string label) => _play.text = label;
    }
}
