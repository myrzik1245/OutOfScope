using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Utils.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.ConfigsManagment
{
    public class LoadConfigsStep : IFlowStep
    {
        private readonly ConfigsProviderService _configsProviderService;

        public LoadConfigsStep(ConfigsProviderService configsProviderService)
        {
            _configsProviderService = configsProviderService;
        }

        public string Name => "Load Configs";

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            return _configsProviderService.Load(cancellationToken, new CountProgressLogger("Load Configs"));
        }
    }
}
