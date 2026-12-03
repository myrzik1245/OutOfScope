using _Project.Develop.Runtime.Gameplay.Features.HoleFeature;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Utils.Progress;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class CreateGameplayHolesStep : IFlowStep
    {
        private readonly IHoleContainer _holeContainer;

        public CreateGameplayHolesStep(IHoleContainer holeContainer)
        {
            _holeContainer = holeContainer;
        }

        public string Name => "Create gameplay holes";

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            return _holeContainer.CreateHolesAsync(cancellationToken, new CountProgressLogger("Hole created"));
        }
    }
}
