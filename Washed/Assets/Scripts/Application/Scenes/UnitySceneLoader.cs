using System;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DeadWater.Application.Scenes
{
    internal sealed class UnitySceneLoader : ISceneLoader
    {
        public SceneId? ActiveScene => SceneManager.GetActiveScene().path switch
        {
            "Assets/Scenes/MainMenu.unity" => SceneId.MainMenu,
            "Assets/Scenes/Harbor.unity" => SceneId.Harbor,
            "Assets/Scenes/Expedition.unity" => SceneId.Expedition,
            _ => null
        };

        // Let Unity unload the outgoing scope and keep the persistent application root.
        public async Task LoadSceneAsync(SceneId destination, Action<float> reportProgress)
        {
            string path = $"Assets/Scenes/{destination}.unity";
            if (SceneUtility.GetBuildIndexByScenePath(path) < 0)
            {
                throw new InvalidOperationException($"Enable {path} in the build scene list.");
            }

            var operation = SceneManager.LoadSceneAsync(path, LoadSceneMode.Single);
            if (operation == null)
            {
                throw new InvalidOperationException($"Unity could not start loading {path}.");
            }

            while (!operation.isDone)
            {
                reportProgress(operation.progress);
                await Awaitable.NextFrameAsync();
            }

            ValidateSceneScope(destination);
        }

        // Confirm that the expected child container finished building before announcing success.
        private static void ValidateSceneScope(SceneId destination)
        {
            var scene = SceneManager.GetActiveScene();
            SceneScope scope = destination switch
            {
                SceneId.MainMenu => UnityEngine.Object.FindAnyObjectByType<MainMenuScope>(),
                SceneId.Harbor => UnityEngine.Object.FindAnyObjectByType<HarborScope>(),
                SceneId.Expedition => UnityEngine.Object.FindAnyObjectByType<ExpeditionScope>(),
                _ => null
            };

            if (scope == null || scope.gameObject.scene != scene || scope.Container == null ||
                scope.Parent is not ApplicationLifetimeScope)
            {
                throw new InvalidOperationException($"The {destination} scene scope did not initialize.");
            }
        }
    }
}
