using _Project.Develop.Runtime.Gameplay.Features.BoardFeature;
using _Project.Develop.Runtime.Gameplay.Features.CharactersFeature;
using _Project.Develop.Runtime.Gameplay.Features.GameLoop;
using _Project.Develop.Runtime.Gameplay.Features.GenerationFeature;
using _Project.Develop.Runtime.Gameplay.Features.HoleFeature;
using _Project.Develop.Runtime.Gameplay.Features.PlayerFeature;
using _Project.Develop.Runtime.Gameplay.Features.ScoreFeature;
using _Project.Develop.Runtime.Gameplay.Features.SpawnFeature;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Meta.Features.WalletFeature;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.Register<ICharactersSpawner, CharactersSpawnerService>(Lifetime.Singleton);
            builder.Register<GameplayStatesFactory>(Lifetime.Singleton);
            builder.Register<SessionWallet>(Lifetime.Singleton);
            builder.Register<GameplayStartupSteps>(Lifetime.Singleton);
            builder.Register<CreateGameplayHolesStep>(Lifetime.Transient);
            builder.Register<InitializeBoardStep>(Lifetime.Transient);
            builder.Register<ScoreService>(Lifetime.Singleton);
            builder.Register<FlowStepsFactory>(Lifetime.Singleton);
            builder.Register<GenerationFactory>(Lifetime.Singleton);

            builder.Register<GameplayBootstrap>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<HolesContainer>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<BoardService>(Lifetime.Singleton).AsImplementedInterfaces();
            builder.Register<CharactersFactory>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<PlayerService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<GameSession>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
        }
    }
}
