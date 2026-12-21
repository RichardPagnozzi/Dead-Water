using DeadWater.Core.Events;
using DeadWater.Gameplay.Data;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace DeadWater.Application
{
    [DisallowMultipleComponent]
    public sealed class ApplicationLifetimeScope : LifetimeScope
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitializeApplicationScope()
        {
            new GameObject("[Dead Water]").AddComponent<ApplicationLifetimeScope>();
        }

        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }

        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<EventManager>(Lifetime.Singleton).As<IEventManager>();
            var database = Resources.Load<GameDatabase>(GameDatabase.ResourcePath);
            if (database == null)
                throw new System.InvalidOperationException($"Missing Resources/{GameDatabase.ResourcePath}.asset");
            builder.RegisterInstance<IGameDatabase>(database.CreateDefinitionIndex());
        }
    }
}
