using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace DeadWater.Application.Persistence
{
    [JsonObject(ItemRequired = Required.Always)]
    public sealed class PlayerProfile
    {
        public long Experience { get; set; }
        public long Money { get; set; }
        public PlayerStatistics Statistics { get; set; } = new();
        public List<OwnedBoat> Boats { get; set; } = new();

        // Profiles created before expeditions start with an empty cargo store.
        [JsonProperty(Required = Required.DisallowNull)]
        public Dictionary<string, int> StoredCargo { get; set; } = new();

        // Reject invalid permanent progress before loading or replacing a save.
        internal void ValidateProfile()
        {
            if (Experience < 0 || Money < 0 || Statistics == null || Boats == null || StoredCargo == null)
            {
                throw new InvalidDataException("Missing profile data or negative experience or money.");
            }

            Statistics.ValidateStatistics();
            foreach (var item in StoredCargo)
            {
                if (string.IsNullOrWhiteSpace(item.Key) || item.Value <= 0)
                {
                    throw new InvalidDataException("Invalid cargo definition ID or quantity.");
                }
            }

            foreach (var boat in Boats)
            {
                if (boat == null || string.IsNullOrWhiteSpace(boat.DefinitionId) || boat.PurchasedSlots < 0)
                {
                    throw new InvalidDataException("Invalid boat definition ID or purchased slot count.");
                }
            }
        }
    }

    [JsonObject(ItemRequired = Required.Always)]
    public sealed class OwnedBoat
    {
        public string DefinitionId { get; set; }
        public int PurchasedSlots { get; set; }
    }

    [JsonObject(ItemRequired = Required.Always)]
    public sealed class PlayerStatistics
    {
        public long EnemiesDefeated { get; set; }
        public long FishCaught { get; set; }
        public int HighestWave { get; set; }

        // Keep lifetime counters nonnegative across all expeditions.
        internal void ValidateStatistics()
        {
            if (EnemiesDefeated < 0 || FishCaught < 0 || HighestWave < 0)
            {
                throw new InvalidDataException("Lifetime statistics cannot be negative.");
            }
        }
    }
}
