using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace DeadWater.Gameplay.Expeditions
{
    public enum ExpeditionOutcome
    {
        Extracted,
        Victory,
        Defeat
    }

    public sealed class ExpeditionSession
    {
        private readonly Stopwatch _elapsed = new();
        private readonly Dictionary<string, int> _cargo = new();

        public ExpeditionSettings Settings { get; }
        public int CurrentWave { get; set; }
        public long ExperienceEarned { get; set; }
        public long EnemiesKilled { get; set; }
        public long FishCaught { get; set; }
        public TimeSpan ElapsedTime => _elapsed.Elapsed;
        public IReadOnlyDictionary<string, int> Cargo => _cargo;

        // Keep run-specific progress separate from permanent player data.
        public ExpeditionSession(ExpeditionSettings settings)
        {
            Settings = settings ?? throw new ArgumentNullException(nameof(settings));
        }

        // Exclude scene loading time from the expedition duration.
        public void StartTimer() => _elapsed.Start();

        // Freeze elapsed time once the outcome is committed.
        public void StopTimer() => _elapsed.Stop();

        // Accumulate temporary items by stable definition ID until extraction.
        public void AddCargo(string definitionId, int quantity = 1)
        {
            if (string.IsNullOrWhiteSpace(definitionId))
            {
                throw new ArgumentException("Cargo requires a definition ID.", nameof(definitionId));
            }

            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity));
            }

            _cargo.TryGetValue(definitionId, out int current);
            _cargo[definitionId] = checked(current + quantity);
        }
    }
}
