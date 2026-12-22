using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class HarborView : MonoBehaviour
    {
        private Button _depart;
        private Button _log;
        private Button _menu;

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
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _depart = root.Q<Button>("depart");
            _log = root.Q<Button>("log");
            _menu = root.Q<Button>("menu");
        }

        // Display banked currency from the current player profile.
        public void SetBalance(long money) => GetComponent<UIDocument>().rootVisualElement.Q<Label>("balance").text = $"{money:N0} coins";
    }
}
