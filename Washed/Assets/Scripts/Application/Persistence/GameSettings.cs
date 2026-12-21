using System.IO;
using Newtonsoft.Json;

namespace DeadWater.Application.Persistence
{
    [JsonObject(ItemRequired = Required.Always)]
    public sealed class GameSettings
    {
        public float MasterVolume { get; set; } = 1f;
        public float MusicVolume { get; set; } = 1f;
        public float EffectsVolume { get; set; } = 1f;

        // Reject nonfinite values and volumes outside the normalized range.
        internal void ValidateSettings()
        {
            if (!IsValidVolume(MasterVolume) || !IsValidVolume(MusicVolume) || !IsValidVolume(EffectsVolume))
            {
                throw new InvalidDataException("Volume values must be between zero and one.");
            }
        }

        // Both comparisons must succeed so NaN cannot pass validation.
        private static bool IsValidVolume(float volume) => volume >= 0f && volume <= 1f;
    }
}
