using _Project.Develop.Runtime.Infrastructure.SceneManagment;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public class SceneTransitionService
    {
        private readonly ScenesService _scenesService;

        private bool _isRunning;

        public SceneTransitionService(ScenesService scenesService)
        {
            _scenesService = scenesService;
        }

        public async UniTask SwitchToAsync(
            string sceneKey,
            CancellationToken cancellationToken,
            ISceneInputArgs args = null)
        {
            if (_isRunning)
            {
                Debug.LogWarning($"Transition is already running, switching to scene {sceneKey} ignored");
                return;
            }

            _isRunning = true;
            ISceneBootstrap bootstrap;

            try
            {
                Scene scene = await _scenesService.SwitchToAsync(sceneKey, cancellationToken, args);
                bootstrap = ResolveBootstrap(scene);

                await bootstrap.InitializeAsync(cancellationToken);
            }
            finally
            {
                _isRunning = false;
            }

            bootstrap.Run();
        }

        private ISceneBootstrap ResolveBootstrap(Scene scene)
        {
            LifetimeScope scope = LifetimeScope.Find<LifetimeScope>(scene);

            if (scope == null || scope.Container == null)
                throw new InvalidOperationException();

            return scope.Container.Resolve<ISceneBootstrap>();
        }
    }
}
