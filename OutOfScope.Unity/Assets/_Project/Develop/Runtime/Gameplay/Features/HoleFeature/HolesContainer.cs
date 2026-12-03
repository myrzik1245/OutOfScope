using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.Gameplay.Features.GenerationFeature;
using _Project.Develop.Runtime.Infrastructure.ConfigsManagment;
using _Project.Develop.Runtime.Meta.Features.LevelsFeature;
using _Project.Develop.Runtime.Utils.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;

namespace _Project.Develop.Runtime.Gameplay.Features.HoleFeature
{
    public class HolesContainer : IHoleContainer
    {
        private readonly ConfigsProviderService _configsProviderService;
        private readonly GameplayInputArgs _gameplayInputArgs;
        private readonly GenerationFactory _generationFactory;

        public HolesContainer(
            ConfigsProviderService configsProviderService,
            GameplayInputArgs gameplayInputArgs,
            GenerationFactory generationFactory)
        {
            _configsProviderService = configsProviderService;
            _gameplayInputArgs = gameplayInputArgs;
            _generationFactory = generationFactory;
        }

        private LevelConfig LevelConfig => _configsProviderService.Get<LevelsConfig>().Levels[_gameplayInputArgs.LevelIndex];
        public IEnumerable<IHole> Holes { get; private set; }

        public async UniTask CreateHolesAsync(CancellationToken cancellationToken, IProgress<CountProgress> progress = null)
        {
            IHolesGeneration holesGeneration = _generationFactory.Create(LevelConfig.GenerationConfig);

            Holes = await holesGeneration.GenerateHolesAsync(cancellationToken, progress);
        }
    }
}
