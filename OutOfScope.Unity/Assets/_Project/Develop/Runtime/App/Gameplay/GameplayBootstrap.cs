using _Project.Develop.Runtime.Gameplay.Features.GameLoop;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayBootstrap : ISceneBootstrap, ITickable, IDisposable
    {
        private readonly GameplayStatesFactory _gameplayStatesFactory;
        private readonly FlowRunner _flowRunner;
        private readonly GameplayStartupSteps _gameplayStartupSteps;

        private GameplayStateMachine _gameplayStateMachine;

        public GameplayBootstrap(
            GameplayStatesFactory gameplayStatesFactory,
            FlowRunner flowRunner,
            GameplayStartupSteps gameplayStartupSteps)
        {
            _gameplayStatesFactory = gameplayStatesFactory;
            _flowRunner = flowRunner;
            _gameplayStartupSteps = gameplayStartupSteps;
        }

        public UniTask InitializeAsync(CancellationToken cancellationToken)
        {
            return _flowRunner.RunAsync("Gameplay startup", _gameplayStartupSteps.Build(), cancellationToken);
        }

        public void Run()
        {
            _gameplayStateMachine = _gameplayStatesFactory.CreateGameplayStateMachine();
            _gameplayStateMachine.Enter();
        }

        public void Tick()
        {
            _gameplayStateMachine?.Update(Time.deltaTime);
        }

        public void Dispose()
        {
            _gameplayStateMachine?.Dispose();
        }
    }
}
