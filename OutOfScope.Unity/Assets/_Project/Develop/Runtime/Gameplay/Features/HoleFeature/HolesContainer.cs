using _Project.Develop.Runtime.App.Gameplay;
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
        private readonly IHolesFactory _holesFactory;
        private readonly List<IHole> _holes = new();

        public HolesContainer(
            ConfigsProviderService configsProviderService,
            GameplayInputArgs gameplayInputArgs,
            IHolesFactory holesFactory)
        {
            _configsProviderService = configsProviderService;
            _gameplayInputArgs = gameplayInputArgs;
            _holesFactory = holesFactory;
        }

        private LevelConfig LevelConfig => _configsProviderService.Get<LevelsConfig>().Levels[_gameplayInputArgs.LevelIndex];
        public IEnumerable<IHole> Holes => _holes;

        public async UniTask CreateHolesAsync(CancellationToken cancellationToken, IProgress<CountProgress> progress = null)
        {
            _holes.Clear();

            List<UniTask<IHole>> tasks = new();

            for (int i = 0; i < LevelConfig.Holes.Count; i++)
                tasks.Add(CreateHoleAsync(LevelConfig.Holes[i], cancellationToken));

            IHole[] holes = await UniTask.WhenAll(tasks);
            _holes.AddRange(holes);
        }

        private UniTask<IHole> CreateHoleAsync(HoleConfigData holeConfigData, CancellationToken cancellationToken)
        {
            return _holesFactory.Create(holeConfigData.PrefabPath, holeConfigData.Position, cancellationToken);
        }
    }
}
