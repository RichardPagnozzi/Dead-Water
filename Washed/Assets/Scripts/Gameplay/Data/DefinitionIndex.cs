using System;
using System.Collections.Generic;
using System.Linq;

namespace DeadWater.Gameplay.Data
{
    public sealed class DefinitionIndex : IGameDatabase
    {
        private readonly Dictionary<string, GameDefinition> _byId = new(StringComparer.Ordinal);
        private readonly Dictionary<Type, object> _byType = new();

        // Index definitions by stable ID and reject missing or duplicate entries.
        public DefinitionIndex(IEnumerable<GameDefinition> definitions)
        {
            if (definitions == null)
            {
                throw new ArgumentNullException(nameof(definitions));
            }

            foreach (var definition in definitions)
            {
                if (definition == null)
                {
                    throw new InvalidOperationException("Missing game definition. Refresh the game database.");
                }

                if (string.IsNullOrWhiteSpace(definition.Id))
                {
                    throw new InvalidOperationException($"Missing ID on {definition.name}. Refresh the game database.");
                }

                if (!_byId.TryAdd(definition.Id, definition))
                {
                    string otherName = _byId[definition.Id].name;
                    throw new InvalidOperationException(
                        $"Duplicate definition ID '{definition.Id}' on {otherName} and {definition.name}.");
                }
            }
        }

        // Return the requested definition or throw when the ID or type does not match.
        public T GetDefinition<T>(string id) where T : GameDefinition
        {
            if (TryGetDefinition<T>(id, out var definition))
            {
                return definition;
            }

            throw new KeyNotFoundException($"No {typeof(T).Name} with ID '{id}'.");
        }

        // Return false for missing IDs and incompatible definition types.
        public bool TryGetDefinition<T>(string id, out T definition) where T : GameDefinition
        {
            definition = id != null && _byId.TryGetValue(id, out var entry) ? entry as T : null;
            return definition != null;
        }

        // Cache a read-only list of definitions assignable to the requested type.
        public IReadOnlyList<T> GetAllDefinitions<T>() where T : GameDefinition
        {
            if (!_byType.TryGetValue(typeof(T), out var result))
            {
                result = Array.AsReadOnly(_byId.Values.OfType<T>().ToArray());
                _byType.Add(typeof(T), result);
            }

            return (IReadOnlyList<T>)result;
        }
    }
}
