using System;
using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
using DeadWater.Presentation.UI;
using UnityEngine;

namespace DeadWater.Application.UI
{
    public sealed class SceneCoordinator
    {
        private readonly ISceneService _scenes;
        private readonly UIRoot _root;
        private readonly ISaveService _saves;
        private readonly IUIService _navigation;

        // Assemble presenters with the navigation history owned by this scene.
        public SceneCoordinator(ISceneService scenes, UIRoot root, ISaveService saves, IUIService navigation)
        {
            _scenes = scenes;
            _root = root;
            _saves = saves;
            _navigation = navigation;
        }

        // Open the menu without creating or loading a save.
        public void OpenMainMenu()
        {
            _navigation.OpenScreen(() => new MainMenuPresenter(
                new MainMenuView(_root.CreateView("MainMenu", UILayer.Screen)), _navigation, this, _saves));
        }

        // Allow direct Play Mode testing without creating a player profile.
        public void OpenHarbor()
        {
            _navigation.OpenScreen(() => new HarborPresenter(
                new HarborView(_root.CreateView("Harbor", UILayer.Screen)), _navigation, this, _saves));
        }

        // Attach the expedition controls to the HUD layer.
        public void OpenExpeditionHUD()
        {
            _navigation.OpenScreen(() => new ExpeditionHUDPresenter(
                new ExpeditionHUDView(_root.CreateView("ExpeditionHUD", UILayer.Hud)), _navigation, this));
        }

        // Show lifetime statistics from either the harbor or the main menu.
        public void OpenVoyageLog()
        {
            _navigation.OpenScreen(() => new VoyageLogPresenter(
                new VoyageLogView(_root.CreateView("VoyageLog", UILayer.Screen)), _navigation, _saves));
        }

        // Request confirmation before performing the supplied action.
        public void OpenConfirmation(string question, string action, Action confirmed)
        {
            _navigation.OpenModal(() => new ConfirmationPresenter(
                new ConfirmationView(_root.CreateView("Confirmation", UILayer.Modal)),
                _navigation, question, action, confirmed));
        }

        // Handle asynchronous failures at the boundary of UI Toolkit's synchronous click callbacks.
        public async void NavigateToScene(SceneId destination)
        {
            try
            {
                await _scenes.LoadSceneAsync(destination);
            }
            catch (Exception error)
            {
                Debug.LogException(error);
                _root.ShowNotification($"Unable to load {destination}.");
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
