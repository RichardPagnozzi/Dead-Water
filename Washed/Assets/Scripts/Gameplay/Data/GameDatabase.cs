using System;
using UnityEngine;

namespace DeadWater.Gameplay.Data
{
    public sealed class GameDatabase : ScriptableObject
    {
        public const string ResourcePath = "DeadWater/GameDatabase";

        [SerializeField] private GameDefinition[] definitions = Array.Empty<GameDefinition>();

        // Load the shared catalog or report its expected location.
        public static GameDatabase LoadGameDatabase()
        {
            var database = Resources.Load<GameDatabase>(ResourcePath);
            if (database == null)
            {
                throw new InvalidOperationException($"Missing Resources/{ResourcePath}.asset");
            }

            return database;
        }

        // Build the runtime lookup tables from the serialized definitions.
        public IGameDatabase CreateDefinitionIndex() => new DefinitionIndex(definitions);
    }
}
