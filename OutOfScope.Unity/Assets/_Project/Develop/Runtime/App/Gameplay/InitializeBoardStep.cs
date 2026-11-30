using _Project.Develop.Runtime.Gameplay.Features.BoardFeature;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class InitializeBoardStep : IFlowStep
    {
        private readonly IBoardService _boardService;

        public InitializeBoardStep(IBoardService boardService)
        {
            _boardService = boardService;
        }

        public string Name => "Initialize board";

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            _boardService.Initialize();
            
            return UniTask.CompletedTask;
        }
    }
}
