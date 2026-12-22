using System;
using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;
using UnityEngine;
using VContainer;

namespace DeadWater.Application.UI
{
    [RequireComponent(typeof(SettingsView))]
    public sealed class SettingsPresenter : MonoBehaviour
    {
        private SettingsView _view;
        private UIManager _ui;
        private ISaveService _saves;

        // Receive external services before the prefab is enabled.
        [Inject]
        public void InitializePresenter(UIManager ui, ISaveService saves)
        {
            _ui = ui;
            _saves = saves;
        }

        // Connect the presenter to the current document controls.
        private void OnEnable()
        {
            _view = GetComponent<SettingsView>();
            var settings = _saves.CurrentSettings;
            _view.SetVolumes(settings.MasterVolume, settings.MusicVolume, settings.EffectsVolume);
            _view.ApplyRequested += ApplySettings;
            _view.BackButtonRequested += _ui.GoBack;
        }

        // Persist all three levels together and keep the screen open on failure.
        private void ApplySettings()
        {
            try
            {
                _saves.SaveSettings(new GameSettings
                {
                    MasterVolume = _view.MasterVolume,
                    MusicVolume = _view.MusicVolume,
                    EffectsVolume = _view.EffectsVolume
                });
            }
            catch (Exception error)
            {
                _ui.ReportError(error, "Could not save settings.");
                return;
            }

            _ui.GoBack();
        }

        // Disconnect the settings controls when the screen closes.
        private void OnDisable()
        {
            _view.ApplyRequested -= ApplySettings;
            _view.BackButtonRequested -= _ui.GoBack;
        }
    }
}
