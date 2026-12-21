using System.Collections.Generic;

namespace DeadWater.Gameplay.Data
{
    public interface IGameDatabase
    {
        // Require a definition with the given ID and type.
        T GetDefinition<T>(string id) where T : GameDefinition;

        // Look up an optional definition without throwing when absent.
        bool TryGetDefinition<T>(string id, out T definition) where T : GameDefinition;

        // Include definitions of the requested type and its subtypes.
        IReadOnlyList<T> GetAllDefinitions<T>() where T : GameDefinition;
    }
}
