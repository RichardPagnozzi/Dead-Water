using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
using DeadWater.Gameplay.Expeditions;

namespace DeadWater.Application
{
    public sealed class GameFlow
    {
        private readonly ISceneService _scenes;
        private readonly ISaveService _saves;
        private PlayerProfile _departureProfile;

        public ExpeditionSession CurrentExpedition { get; private set; }

        // Share the existing profile and scene services across the entire gameplay loop.
        public GameFlow(ISceneService scenes, ISaveService saves)
        {
            _scenes = scenes;
            _saves = saves;
        }

        // Create the single profile before entering the harbor for the first time.
        public Task StartNewGameAsync()
        {
            RequireScene(SceneId.MainMenu);
            _saves.CreateProfile();
            return _scenes.LoadSceneAsync(SceneId.Harbor);
        }

        // Replace progress only after the player confirms a restart in the menu.
        public Task RestartGameAsync()
        {
            RequireScene(SceneId.MainMenu);
            _saves.ReplaceProfile();
            return _scenes.LoadSceneAsync(SceneId.Harbor);
        }

        // Reuse an active profile or restore the saved one before entering the harbor.
        public Task ContinueGameAsync()
        {
            RequireScene(SceneId.MainMenu);
            if (_saves.CurrentProfile == null)
            {
                _saves.LoadProfile();
            }

            return _scenes.LoadSceneAsync(SceneId.Harbor);
        }

        // Publish the session before loading so expedition dependencies can resolve it during setup.
        public async Task StartExpeditionAsync(ExpeditionSettings settings)
        {
            RequireScene(SceneId.Harbor);
            var session = new ExpeditionSession(settings);
            CurrentExpedition = session;
            _departureProfile = _saves.CurrentProfile;
            try
            {
                await _scenes.LoadSceneAsync(SceneId.Expedition);
                session.StartTimer();
            }
            catch
            {
                CurrentExpedition = null;
                _departureProfile = null;
                throw;
            }
        }

        // Commit once before returning so a failed harbor load can be retried without duplicate rewards.
        public Task EndExpeditionAsync(ExpeditionOutcome outcome)
        {
            RequireScene(SceneId.Expedition);
            if (!Enum.IsDefined(typeof(ExpeditionOutcome), outcome))
            {
                throw new ArgumentOutOfRangeException(nameof(outcome));
            }

            // Direct scene previews have no departure profile and never write permanent progress.
            if (_departureProfile != null)
            {
                if (!ReferenceEquals(_departureProfile, _saves.CurrentProfile))
                {
                    throw new InvalidOperationException("The player profile changed during the expedition.");
                }

                SaveExpeditionRewards(_departureProfile, CurrentExpedition, outcome);
            }

            CurrentExpedition?.StopTimer();
            CurrentExpedition = null;
            _departureProfile = null;
            return _scenes.LoadSceneAsync(SceneId.Harbor);
        }

        // Save harbor changes before returning to the main menu.
        public Task ReturnToMainMenuAsync()
        {
            RequireScene(SceneId.Harbor);
            if (_saves.CurrentProfile != null)
            {
                _saves.SaveCurrentProfile();
            }

            return _scenes.LoadSceneAsync(SceneId.MainMenu);
        }

        // Restore the exact previous profile values if the checkpoint cannot be written.
        private void SaveExpeditionRewards(PlayerProfile profile, ExpeditionSession session, ExpeditionOutcome outcome)
        {
            if (session.ExperienceEarned < 0 || session.EnemiesKilled < 0 || session.FishCaught < 0 || session.CurrentWave < 0)
            {
                throw new InvalidOperationException("Expedition counters cannot be negative.");
            }

            long experience = profile.Experience;
            var stats = profile.Statistics;
            var cargo = profile.StoredCargo;
            var updatedCargo = new Dictionary<string, int>(cargo);
            if (outcome != ExpeditionOutcome.Defeat)
            {
                foreach (var item in session.Cargo)
                {
                    updatedCargo.TryGetValue(item.Key, out int count);
                    updatedCargo[item.Key] = checked(count + item.Value);
                }
            }

            try
            {
                profile.Experience = checked(experience + session.ExperienceEarned);
                profile.Statistics = new PlayerStatistics
                {
                    EnemiesDefeated = checked(stats.EnemiesDefeated + session.EnemiesKilled),
                    FishCaught = checked(stats.FishCaught + session.FishCaught),
                    HighestWave = Math.Max(stats.HighestWave, session.CurrentWave)
                };
                profile.StoredCargo = updatedCargo;
                _saves.SaveCurrentProfile();
            }
            catch
            {
                profile.Experience = experience;
                profile.Statistics = stats;
                profile.StoredCargo = cargo;
                throw;
            }
        }

        // Reject stale button callbacks before they change profile or session data.
        private void RequireScene(SceneId expected)
        {
            if (_scenes.IsLoading || _scenes.CurrentScene != expected)
            {
                throw new InvalidOperationException($"This action requires an active {expected} scene.");
            }
        }
    }
}
