using System;
using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;

namespace DeadWater.Application.UI
{
    public sealed class SettingsPresenter : ScreenPresenter<SettingsView>
    {
        private readonly ISaveService _saves;
        private readonly SceneCoordinator _coordinator;

        // Edit a copy of the saved volume levels until the player applies them.
        public SettingsPresenter(SettingsView view, IUIService navigation, SceneCoordinator coordinator,
            ISaveService saves, GameSettings settings) : base(view, navigation)
        {
            _saves = saves;
            _coordinator = coordinator;
            View.SetVolumes(settings.MasterVolume, settings.MusicVolume, settings.EffectsVolume);
            View.ApplyRequested += ApplySettings;
            View.BackButtonRequested += GoBack;
        }

        // Persist all three levels together and keep the screen open on failure.
        private void ApplySettings()
        {
            try
            {
                _saves.SaveSettings(new GameSettings
                {
                    MasterVolume = View.MasterVolume,
                    MusicVolume = View.MusicVolume,
                    EffectsVolume = View.EffectsVolume
                });
            }
            catch (Exception error)
            {
                _coordinator.ReportSettingsError(error);
                return;
            }

            GoBack();
        }

        // Disconnect the settings controls when the screen closes.
        protected override void RemoveListeners()
        {
            View.ApplyRequested -= ApplySettings;
            View.BackButtonRequested -= GoBack;
        }
    }
}
