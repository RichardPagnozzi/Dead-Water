using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class CollectionView : MonoBehaviour
    {
        private Button _back;
        private ScrollView _cargo;

        public event Action BackButtonRequested
        {
            add => _back.clicked += value;
            remove => _back.clicked -= value;
        }

        // Bind the Collection layout to its controls.
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _back = root.Q<Button>("back");
            _cargo = root.Q<ScrollView>("cargo");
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
