using System;
using System.Threading.Tasks;
using DeadWater.Application.Persistence;
using DeadWater.Presentation.UI;
using UnityEngine;

namespace DeadWater.Application.UI
{
    public sealed class SceneCoordinator
    {
        private readonly GameFlow _flow;
        private readonly UIRoot _root;
        private readonly ISaveService _saves;
        private readonly IUIService _navigation;

        // Assemble presenters with the navigation history owned by this scene.
        public SceneCoordinator(GameFlow flow, UIRoot root, ISaveService saves, IUIService navigation)
        {
            _flow = flow;
            _root = root;
            _saves = saves;
            _navigation = navigation;
        }

        // Open the menu without creating or loading a save.
        public void OpenMainMenu()
        {
            _navigation.OpenScreen(() => new MainMenuPresenter(
                new MainMenuView(_root.CreateView("MainMenu", UILayer.Screen)), _navigation, this, _saves, _flow));
        }

        // Allow direct Play Mode testing without creating a player profile.
        public void OpenHarbor()
        {
            _navigation.OpenScreen(() => new HarborPresenter(
                new HarborView(_root.CreateView("Harbor", UILayer.Screen)), _navigation, this, _saves, _flow));
        }

        // Attach the expedition controls to the HUD layer.
        public void OpenExpeditionHUD()
        {
            _navigation.OpenScreen(() => new ExpeditionHUDPresenter(
                new ExpeditionHUDView(_root.CreateView("ExpeditionHUD", UILayer.Hud)), _navigation, this, _flow));
        }

        // Show lifetime statistics from either the harbor or the main menu.
        public void OpenVoyageLog()
        {
            _navigation.OpenScreen(() => new VoyageLogPresenter(
                new VoyageLogView(_root.CreateView("VoyageLog", UILayer.Screen)), _navigation, _saves));
        }

        // Open the cargo list even when the player has no save.
        public void OpenCollection()
        {
            _navigation.OpenScreen(() => new CollectionPresenter(
                new CollectionView(_root.CreateView("Collection", UILayer.Screen)), _navigation, _saves.CurrentProfile));
        }

        // Load preferences before attaching the screen so a failed read leaves the menu usable.
        public void OpenSettings()
        {
            try
            {
                var settings = _saves.CurrentSettings;
                _navigation.OpenScreen(() => new SettingsPresenter(
                    new SettingsView(_root.CreateView("Settings", UILayer.Screen)), _navigation, this, _saves, settings));
            }
            catch (Exception error)
            {
                ReportSettingsError(error);
            }
        }

        // Report preferences errors independently of the player profile.
        public void ReportSettingsError(Exception error)
        {
            Debug.LogException(error);
            _root.ShowNotification("Could not read or save settings. Check the Console and try again.");
        }

        // Request confirmation before performing the supplied action.
        public void OpenConfirmation(string question, string action, Action confirmed)
        {
            _navigation.OpenModal(() => new ConfirmationPresenter(
                new ConfirmationView(_root.CreateView("Confirmation", UILayer.Modal)),
                _navigation, question, action, confirmed));
        }

        // Handle asynchronous failures at the boundary of UI Toolkit's synchronous click callbacks.
        public async void RunGameAction(Func<Task> action)
        {
            try
            {
                await action();
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                _root.ShowNotification("Could not complete the action. Check the Console and try again.");
            }
        }

        // Keep the menu usable when save data is inaccessible or invalid.
        public void ReportProfileError(Exception error)
        {
            Debug.LogException(error);
            _root.ShowNotification("Cannot open your profile. Check the save files and try again.");
        }
    }
}
