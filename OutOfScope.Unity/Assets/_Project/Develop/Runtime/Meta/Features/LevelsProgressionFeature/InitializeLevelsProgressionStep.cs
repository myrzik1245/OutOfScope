using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Meta.Features.LevelsProgressionFeature;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Meta.Features.LevelsProgressionFeature
{
    public class InitializeLevelsProgressionStep : IFlowStep
    {
        private readonly LevelsProgressionService _levelsProgressionService;

        public InitializeLevelsProgressionStep(LevelsProgressionService levelsProgressionService)
        {
            _levelsProgressionService = levelsProgressionService;
        }

        public string Name => "Initialize Levels Progression";

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            _levelsProgressionService.Initialize();
            _levelsProgressionService.UnlockLevel(0);

            return UniTask.CompletedTask;
        }
    }
}
