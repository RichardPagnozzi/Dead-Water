using System;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class ExpeditionHUDView : ScreenView
    {
        private readonly Button _return;

        public event Action ReturnRequested
        {
            add => _return.clicked += value;
            remove => _return.clicked -= value;
        }

        // Bind the ExpeditionHUD layout to its user actions.
        public ExpeditionHUDView(VisualElement root) : base(root)
        {
            _return = RequireElement<Button>("return");
        }
    }
}
