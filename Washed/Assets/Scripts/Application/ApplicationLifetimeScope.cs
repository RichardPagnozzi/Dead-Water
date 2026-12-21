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
        // Create the application root before the first scene loads.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void InitializeApplicationScope()
        {
            new GameObject("[Dead Water]").AddComponent<ApplicationLifetimeScope>();
        }

        // Keep the root alive across scene changes and initialize VContainer.
        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }

        // Share one event manager and definition index across all child scopes.
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<EventManager>(Lifetime.Singleton).As<IEventManager>();

            var database = GameDatabase.LoadGameDatabase();
            builder.RegisterInstance<IGameDatabase>(database.CreateDefinitionIndex());
        }
    }
}
