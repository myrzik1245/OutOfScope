using _Project.Develop.Runtime.App.Gameplay;
using _Project.Develop.Runtime.App.MainMenu;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.DataManagment.DataProviders;
using _Project.Develop.Runtime.Infrastructure.InputService;
using _Project.Develop.Runtime.Meta.Features.LevelsProgressionFeature;
using _Project.Develop.Runtime.Meta.Features.WalletFeature;
using _Project.Develop.Runtime.Meta.Features.WalletFeature.Slot;
using _Project.Develop.Runtime.Meta.SaveData;
using _Project.Develop.Runtime.Utils.StateMachineCore.States;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.GameLoop.States
{
    public class WinState : State, IUpdatableState
    {
        private readonly IInputService _inputService;
        private readonly SceneNavigation _sceneNavigation;
        private readonly PlayerWallet _playerWallet;
        private readonly DataProvider<PlayerData> _playerDataProvider;
        private readonly GameSession _gameSession;
        private readonly LevelsProgressionService _levelsProgressionService;
        private readonly GameplayInputArgs _gameplayInputArgs;

        public WinState(
            IInputService inputService,
            SceneNavigation sceneNavigation,
            PlayerWallet playerWallet,
            DataProvider<PlayerData> playerDataProvider,
            GameSession gameSession,
            LevelsProgressionService levelsProgressionService,
            GameplayInputArgs gameplayInputArgs)
        {
            _inputService = inputService;
            _sceneNavigation = sceneNavigation;
            _playerWallet = playerWallet;
            _playerDataProvider = playerDataProvider;
            _gameSession = gameSession;
            _levelsProgressionService = levelsProgressionService;
            _gameplayInputArgs = gameplayInputArgs;
        }

        public override void Enter()
        {
            Debug.Log("You win");

            foreach (IReadOnlyWalletSlot sessionWalletSlot in _gameSession.SessionWallet.Slots)
                _playerWallet.Add(sessionWalletSlot.CurrencyType, sessionWalletSlot.Amount.Value);

            _levelsProgressionService.CompleateLevel(_gameplayInputArgs.LevelIndex);
            _levelsProgressionService.UnlockLevel(_gameplayInputArgs.LevelIndex + 1);

            _playerDataProvider.SaveAsync().Forget();
        }

        public void Update(float deltaTime)
        {
            if (_inputService.Continue.Down)
                _sceneNavigation.OpenMainMenu();
        }
    }
}
