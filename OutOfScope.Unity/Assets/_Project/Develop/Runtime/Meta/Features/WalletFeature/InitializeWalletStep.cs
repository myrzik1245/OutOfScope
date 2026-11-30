using _Project.Develop.Runtime.Infrastructure.ConfigsManagment;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Meta.Features.WalletFeature;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Meta.Features.WalletFeature
{
    public class InitializeWalletStep : IFlowStep
    {
        private readonly ConfigsProviderService _configsProviderService;
        private readonly Wallet _wallet;

        public InitializeWalletStep(ConfigsProviderService configsProviderService, Wallet wallet)
        {
            _configsProviderService = configsProviderService;
            _wallet = wallet;
        }

        public string Name => "Initialize Wallet";

        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            foreach (WalletSlotConfigData slotData in _configsProviderService.Get<WalletStartConfig>().StartSlotData)
                _wallet.Add(slotData.Type, slotData.Amount);

            return UniTask.CompletedTask;
        }
    }
}
