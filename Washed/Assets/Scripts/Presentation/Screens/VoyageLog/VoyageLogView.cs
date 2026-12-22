using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class VoyageLogView : MonoBehaviour
    {
        private Button _back;

        public event Action BackRequestedByButton
        {
            add => _back.clicked += value;
            remove => _back.clicked -= value;
        }

        // Bind the VoyageLog layout to its user actions.
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _back = root.Q<Button>("back");
        }

        // Render lifetime counters without holding a reference to the profile.
        public void SetStatistics(long experience, long enemies, long fish, int wave)
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            root.Q<Label>("experience").text = experience.ToString("N0");
            root.Q<Label>("enemies").text = enemies.ToString("N0");
            root.Q<Label>("fish").text = fish.ToString("N0");
            root.Q<Label>("wave").text = wave.ToString("N0");
        }
    }
}
