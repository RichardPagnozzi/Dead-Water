using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class ConfirmationView : MonoBehaviour
    {
        private Button _cancel;
        private Button _confirm;

        public event Action CancelRequested
        {
            add => _cancel.clicked += value;
            remove => _cancel.clicked -= value;
        }

        public event Action ConfirmRequested
        {
            add => _confirm.clicked += value;
            remove => _confirm.clicked -= value;
        }

        // Bind the Confirmation layout to its user actions.
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _cancel = root.Q<Button>("cancel");
            _confirm = root.Q<Button>("confirm");
        }

        // Set the question and button label for the current action.
        public void SetPrompt(string question, string action)
        {
            GetComponent<UIDocument>().rootVisualElement.Q<Label>("question").text = question;
            _confirm.text = action;
        }
    }
}
