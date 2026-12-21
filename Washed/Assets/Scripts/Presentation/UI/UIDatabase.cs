using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class UIDatabase : ScriptableObject
    {
        public const string ResourcePath = "DeadWater/UIDatabase";

        [SerializeField] private PanelSettings panelSettings = null;
        [SerializeField] private VisualTreeAsset[] layouts = Array.Empty<VisualTreeAsset>();

        public PanelSettings PanelSettings => panelSettings;

        // Resolve a layout by its UXML filename, independent of its folder.
        public VisualTreeAsset GetLayout(string layoutName)
        {
            foreach (var layout in layouts)
            {
                if (layout != null && layout.name == layoutName)
                {
                    return layout;
                }
            }

            throw new InvalidOperationException($"Missing UI layout '{layoutName}' in the UI database.");
        }
    }
}
