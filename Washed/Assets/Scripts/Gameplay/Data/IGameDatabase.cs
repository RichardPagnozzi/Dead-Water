using System.Collections.Generic;

namespace DeadWater.Gameplay.Data
{
    public interface IGameDatabase
    {
        T GetDefinition<T>(string id) where T : GameDefinition;
        bool TryGetDefinition<T>(string id, out T definition) where T : GameDefinition;
        IReadOnlyList<T> GetAllDefinitions<T>() where T : GameDefinition;
    }
}
