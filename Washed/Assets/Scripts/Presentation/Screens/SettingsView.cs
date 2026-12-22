using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    [RequireComponent(typeof(UIDocument))]
    [DefaultExecutionOrder(-10)]
    public sealed class SettingsView : MonoBehaviour
    {
        private Button _apply;
        private Button _back;
        private Slider _master;
        private Slider _music;
        private Slider _effects;

        public event Action ApplyRequested
        {
            add => _apply.clicked += value;
            remove => _apply.clicked -= value;
        }

        public event Action BackButtonRequested
        {
            add => _back.clicked += value;
            remove => _back.clicked -= value;
        }

        // Bind the Settings layout to its controls.
        private void OnEnable()
        {
            var root = GetComponent<UIDocument>().rootVisualElement;
            _apply = root.Q<Button>("apply");
            _back = root.Q<Button>("back");
            _master = root.Q<Slider>("master");
            _music = root.Q<Slider>("music");
            _effects = root.Q<Slider>("effects");
        }

        public float MasterVolume => _master.value;
        public float MusicVolume => _music.value;
        public float EffectsVolume => _effects.value;

        // Populate the controls without changing the saved preferences.
        public void SetVolumes(float master, float music, float effects)
        {
            _master.SetValueWithoutNotify(master);
            _music.SetValueWithoutNotify(music);
            _effects.SetValueWithoutNotify(effects);
        }
    }
}
