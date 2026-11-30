using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Meta.Features.LevelsFeature;
using _Project.Develop.Runtime.Meta.Features.WalletFeature;
using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.App.MainMenu
{
    public class MainMenuBootstrap : ISceneBootstrap
    {
        private readonly WalletLogger _walletLogger;
        private readonly LevelsLogger _levelsLogger;

        public MainMenuBootstrap(WalletLogger walletLogger, LevelsLogger levelsLogger)
        {
            _walletLogger = walletLogger;
            _levelsLogger = levelsLogger;
        }

        public UniTask InitializeAsync(CancellationToken cancellationToken)
        {
            return UniTask.CompletedTask;
        }

        public void Run()
        {
            _walletLogger.Show();
            _levelsLogger.Show();
        }
    }
}
