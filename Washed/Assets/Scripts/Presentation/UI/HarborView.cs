using System;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class HarborView : ScreenView
    {
        private readonly Button _depart;
        private readonly Button _log;
        private readonly Button _menu;

        public event Action DepartRequested
        {
            add => _depart.clicked += value;
            remove => _depart.clicked -= value;
        }

        public event Action LogRequested
        {
            add => _log.clicked += value;
            remove => _log.clicked -= value;
        }

        public event Action MenuRequested
        {
            add => _menu.clicked += value;
            remove => _menu.clicked -= value;
        }

        // Bind the Harbor layout to its user actions.
        public HarborView(VisualElement root) : base(root)
        {
            _depart = RequireElement<Button>("depart");
            _log = RequireElement<Button>("log");
            _menu = RequireElement<Button>("menu");
        }

        // Display banked currency from the current player profile.
        public void SetBalance(long money) => RequireElement<Label>("balance").text = $"{money:N0} coins";
    }
}
