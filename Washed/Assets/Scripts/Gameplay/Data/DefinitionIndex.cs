using System;
using System.Collections.Generic;
using System.Linq;

namespace DeadWater.Gameplay.Data
{
    public sealed class DefinitionIndex : IGameDatabase
    {
        private readonly Dictionary<string, GameDefinition> _byId = new(StringComparer.Ordinal);
        private readonly Dictionary<Type, object> _byType = new();

        public DefinitionIndex(IEnumerable<GameDefinition> definitions)
        {
            if (definitions == null) throw new ArgumentNullException(nameof(definitions));
            foreach (var definition in definitions)
            {
                if (definition == null)
                    throw new InvalidOperationException("Missing game definition. Refresh the game database.");
                if (string.IsNullOrWhiteSpace(definition.Id))
                    throw new InvalidOperationException($"Missing ID on {definition.name}. Refresh the game database.");
                if (!_byId.TryAdd(definition.Id, definition))
                    throw new InvalidOperationException($"Duplicate definition ID '{definition.Id}' on " + $"{_byId[definition.Id].name} and {definition.name}.");
            }
        }

        public T GetDefinition<T>(string id) where T : GameDefinition
        {
            if (TryGetDefinition<T>(id, out var definition)) return definition;
            throw new KeyNotFoundException($"No {typeof(T).Name} with ID '{id}'.");
        }

        public bool TryGetDefinition<T>(string id, out T definition) where T : GameDefinition
        {
            definition = id != null && _byId.TryGetValue(id, out var entry) ? entry as T : null;
            return definition != null;
        }

        public IReadOnlyList<T> GetAllDefinitions<T>() where T : GameDefinition
        {
            if (!_byType.TryGetValue(typeof(T), out var result))
                _byType[typeof(T)] = result = Array.AsReadOnly(_byId.Values.OfType<T>().ToArray());
            return (IReadOnlyList<T>)result;
        }
    }
}
