using System;
using System.IO;
using System.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace DeadWater.Application.Persistence
{
    internal static class JsonSaveCodec
    {
        private const int CurrentVersion = 1;
        private static readonly UTF8Encoding Utf8 = new(false, true);

        // Keep the on-disk representation separate from file replacement and recovery.
        internal static byte[] EncodeSave<T>(T data)
        {
            string json = JsonConvert.SerializeObject(new { Version = CurrentVersion, Data = data }, Formatting.Indented);
            return Utf8.GetBytes(json);
        }

        // Check the version before binding JSON to the current data model.
        internal static T DecodeSave<T>(byte[] bytes) where T : class
        {
            try
            {
                string json = Utf8.GetString(bytes).TrimStart('\uFEFF');
                var document = JObject.Parse(json, new JsonLoadSettings
                {
                    DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error
                });
                var version = document["Version"];
                if (version?.Type != JTokenType.Integer)
                {
                    throw new InvalidDataException("The save has no valid version.");
                }

                // Unsupported versions must never trigger rollback to an older backup.
                if (version.ToString() != CurrentVersion.ToString())
                {
                    throw new NotSupportedException($"Unsupported save version {version}.");
                }

                if (document["Data"] is not JObject data)
                {
                    throw new InvalidDataException("The save payload is missing.");
                }

                return data.ToObject<T>() ?? throw new InvalidDataException("Empty save payload.");
            }
            catch (Exception error) when (error is JsonException or DecoderFallbackException or OverflowException)
            {
                throw new InvalidDataException("Could not read the save JSON.", error);
            }
        }
    }
}
