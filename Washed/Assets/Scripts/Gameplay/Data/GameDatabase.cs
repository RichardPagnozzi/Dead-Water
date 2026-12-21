using System;
using UnityEngine;

namespace DeadWater.Gameplay.Data
{
    public sealed class GameDatabase : ScriptableObject
    {
        public const string ResourcePath = "DeadWater/GameDatabase";

        [SerializeField] private GameDefinition[] definitions = Array.Empty<GameDefinition>();

        public IGameDatabase CreateDefinitionIndex() => new DefinitionIndex(definitions);
    }
}
