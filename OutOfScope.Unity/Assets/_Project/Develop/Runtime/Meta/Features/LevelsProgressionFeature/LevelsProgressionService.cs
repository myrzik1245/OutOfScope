using _Project.Develop.Runtime.Infrastructure.ConfigsManagment;
using _Project.Develop.Runtime.Infrastructure.DataManagment.DataProviders;
using _Project.Develop.Runtime.Meta.Features.LevelsFeature;
using _Project.Develop.Runtime.Meta.SaveData;
using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Meta.Features.LevelsProgressionFeature
{
    public class LevelsProgressionService : IDataHandler<PlayerData>
    {
        private readonly ConfigsProviderService _configsProviderService;
        private readonly List<Level> _levels = new();

        public LevelsProgressionService(ConfigsProviderService configsProviderService)
        {
            _configsProviderService = configsProviderService;
        }

        public IReadOnlyList<IReadOnlyLevel> Levels => _levels;

        private LevelsConfig LevelsConfig => _configsProviderService.Get<LevelsConfig>();

        public void Initialize()
        {
            // for (int i = 0; i < LevelsConfig.Levels.Count; i++)
            //     _levels.Add(new Level());
        }

        public void CompleateLevel(int levelIndex)
        {
            if (IndexInRange(levelIndex) == false)
                return;

            _levels[levelIndex].Compleate();
        }

        public void UnlockLevel(int levelIndex)
        {
            if (IndexInRange(levelIndex) == false)
                return;

            _levels[levelIndex].Unlock();
        }

        public bool HasLevel(int levelIndex)
        {
            if (IndexInRange(levelIndex) == false)
                return false;

            return true;
        }

        public bool IsLevelUnlocked(int levelIndex)
        {
            if (IndexInRange(levelIndex) == false)
                throw new ArgumentOutOfRangeException(nameof(levelIndex));

            if (levelIndex == 0)
                return true;

            return _levels[levelIndex].IsUnlocked;
        }

        public void ReadFrom(PlayerData data)
        {
            LevelsData levelsData = data.LevelsData;

            if (levelsData == null)
            {
                List<LevelData> levels = new();

                foreach (LevelConfig levelConfig in LevelsConfig.Levels)
                    levels.Add(new LevelData());

                levels[0].IsUnLocked = true;

                levelsData = new LevelsData()
                {
                    Levels = levels,
                };
            }

            _levels.Clear();
            
            foreach (LevelData levelData in levelsData.Levels)
                _levels.Add(new Level(levelData.IsCompleted, levelData.IsUnLocked));
        }

        public void WriteTo(PlayerData data)
        {
            List<LevelData> levels = new();

            foreach (IReadOnlyLevel readOnlyLevel in Levels)
                levels.Add(new LevelData() {IsCompleted = readOnlyLevel.IsCompleated, IsUnLocked = readOnlyLevel.IsUnlocked});

            data.LevelsData = new LevelsData() {Levels = levels};
        }

        private bool IndexInRange(int index)
        {
            return index >= 0 && index < _levels.Count;
        }
    }
}
