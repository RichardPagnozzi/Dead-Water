using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class ExpeditionHUDView : MonoBehaviour
    {
        private Button _return;

        public event Action ReturnRequested
        {
            add => _return.clicked += value;
            remove => _return.clicked -= value;
        }

        // Bind the ExpeditionHUD layout to its user actions.
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _return = root.Q<Button>("return");
        }
    }
}
