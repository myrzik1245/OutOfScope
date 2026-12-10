using _Project.Develop.Runtime.Infrastructure.DataManagment.DataProviders;
using _Project.Develop.Runtime.Infrastructure.Flow;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Meta.SaveData
{
    public class LoadPlayerDataStep : IFlowStep
    {
        private readonly DataProvider<PlayerData> _playerDataProvider;

        public LoadPlayerDataStep(DataProvider<PlayerData> playerDataProvider)
        {
            _playerDataProvider = playerDataProvider;
        }

        public string Name => "Load player data";
        
        public UniTask ExecuteAsync(CancellationToken cancellationToken)
        {
            return _playerDataProvider.LoadAsync(cancellationToken);
        }
    }
}
