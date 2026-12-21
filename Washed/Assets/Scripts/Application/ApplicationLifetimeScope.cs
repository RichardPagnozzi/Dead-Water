using UnityEngine;
using VContainer.Unity;

namespace DeadWater.Application
{
    [DisallowMultipleComponent]
    public sealed class ApplicationLifetimeScope : LifetimeScope
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Bootstrap()
        {
            new GameObject("[Dead Water]").AddComponent<ApplicationLifetimeScope>();
        }

        protected override void Awake()
        {
            DontDestroyOnLoad(gameObject);
            base.Awake();
        }

    }
}
