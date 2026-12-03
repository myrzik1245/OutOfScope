using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;
using System;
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

        public async UniTask StartAsync(CancellationToken cancellationToken)
        {
            try
            {
                await _flowRunner.RunAsync("App startup", _appStartupSteps.Build(), cancellationToken);
            }
            catch (OperationCanceledException)
            {
            }
        }
    }
}
