using System;
using System.Collections.Generic;
using System.Linq;

namespace DeadWater.Gameplay.Expeditions
{
    public sealed class ExpeditionSettings
    {
        public string MapId { get; }
        public string BoatId { get; }
        public IReadOnlyList<string> LoadoutIds { get; }
        public string DifficultyId { get; }

        // Snapshot selections so later harbor edits cannot change a run in progress.
        public ExpeditionSettings(string mapId = null, string boatId = null,
            IEnumerable<string> loadoutIds = null, string difficultyId = null)
        {
            MapId = mapId;
            BoatId = boatId;
            LoadoutIds = Array.AsReadOnly(loadoutIds?.ToArray() ?? Array.Empty<string>());
            DifficultyId = difficultyId;
        }
    }
}
