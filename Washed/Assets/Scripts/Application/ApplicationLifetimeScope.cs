using DeadWater.Application.Persistence;
using DeadWater.Application.Scenes;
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
        public static string SaveDirectory => System.IO.Path.Combine(UnityEngine.Application.persistentDataPath, "Saves");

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

        // Share application services across all child scopes.
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<EventManager>(Lifetime.Singleton).As<IEventManager>();
            builder.Register<UnitySceneLoader>(Lifetime.Singleton).As<ISceneLoader>();
            builder.Register<SceneService>(Lifetime.Singleton).As<ISceneService>();
            builder.RegisterInstance<ISaveService>(new SaveService(SaveDirectory));

            var database = GameDatabase.LoadGameDatabase();
            builder.RegisterInstance<IGameDatabase>(database.CreateDefinitionIndex());
        }
    }
}
