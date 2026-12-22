using System;
using UnityEngine.UIElements;

namespace DeadWater.Presentation.UI
{
    public sealed class SettingsView : ScreenView
    {
        private readonly Button _apply;
        private readonly Button _back;
        private readonly Slider _master;
        private readonly Slider _music;
        private readonly Slider _effects;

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
        public SettingsView(VisualElement root) : base(root)
        {
            _apply = RequireElement<Button>("apply");
            _back = RequireElement<Button>("back");
            _master = RequireElement<Slider>("master");
            _music = RequireElement<Slider>("music");
            _effects = RequireElement<Slider>("effects");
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
