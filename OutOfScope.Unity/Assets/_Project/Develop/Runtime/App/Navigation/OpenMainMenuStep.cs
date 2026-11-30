using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.App.Navigation
{
    public class OpenMainMenuStep : IFlowStep
    {
        private readonly SceneNavigation _sceneNavigation;

        public OpenMainMenuStep(SceneNavigation sceneNavigation)
        {
            _sceneNavigation = sceneNavigation;
        }

        public string Name => "Open Main Menu";

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            _sceneNavigation.OpenMainMenu();

            return UniTask.CompletedTask;
        }
    }
}
