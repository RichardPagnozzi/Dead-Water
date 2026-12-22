using System;
using System.Collections.Generic;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class CollectionView : ScreenView
    {
        private readonly Button _back;
        private readonly ScrollView _cargo;

        public event Action BackButtonRequested
        {
            add => _back.clicked += value;
            remove => _back.clicked -= value;
        }

        // Bind the Collection layout to its controls.
        public CollectionView(VisualElement root) : base(root)
        {
            _back = RequireElement<Button>("back");
            _cargo = RequireElement<ScrollView>("cargo");
        }

        // Display stored items or an empty state for a new player.
        public void ShowCargo(IEnumerable<KeyValuePair<string, int>> items)
        {
            _cargo.Clear();
            if (items != null)
            {
                foreach (var item in items)
                {
                    var label = new Label($"{item.Key}  ×  {item.Value}") { enableRichText = false };
                    label.AddToClassList("cargo-item");
                    _cargo.Add(label);
                }
            }

            if (_cargo.contentContainer.childCount == 0)
            {
                _cargo.Add(new Label("No cargo stored yet."));
            }
        }
    }
}
