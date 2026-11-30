using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;
using System.Threading;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public class AppBootstrap : IAsyncStartable
    {
        private readonly FlowRunner _flowRunner;
        private readonly AppStartupSteps _appStartupSteps;

        public AppBootstrap(FlowRunner flowRunner, AppStartupSteps appStartupSteps)
        {
            _flowRunner = flowRunner;
            _appStartupSteps = appStartupSteps;
        }

        public UniTask StartAsync(CancellationToken cancellationToken)
        {
            return _flowRunner.RunAsync("App startup", _appStartupSteps.Build(), cancellationToken);
        }
    }
}
