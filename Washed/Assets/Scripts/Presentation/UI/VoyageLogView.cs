using System;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class VoyageLogView : ScreenView
    {
        private readonly Button _back;

        public event Action BackRequestedByButton
        {
            add => _back.clicked += value;
            remove => _back.clicked -= value;
        }

        // Bind the VoyageLog layout to its user actions.
        public VoyageLogView(VisualElement root) : base(root)
        {
            _back = RequireElement<Button>("back");
        }

        // Render lifetime counters without holding a reference to the profile.
        public void SetStatistics(long experience, long enemies, long fish, int wave)
        {
            RequireElement<Label>("experience").text = experience.ToString("N0");
            RequireElement<Label>("enemies").text = enemies.ToString("N0");
            RequireElement<Label>("fish").text = fish.ToString("N0");
            RequireElement<Label>("wave").text = wave.ToString("N0");
        }
    }
}
