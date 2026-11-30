using _Project.Develop.Runtime.Infrastructure.ConfigsManagment;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Meta.Features.LevelsProgressionFeature;
using _Project.Develop.Runtime.Meta.Features.WalletFeature;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public class BootstrapLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<AppBootstrap>();
            builder.Register<AppStartupSteps>(Lifetime.Singleton);
            builder.Register<FlowStepsFactory>(Lifetime.Singleton);

            builder.Register<LoadConfigsStep>(Lifetime.Transient);
            builder.Register<InitializeWalletStep>(Lifetime.Transient);
            builder.Register<InitializeLevelsProgressionStep>(Lifetime.Transient);
            builder.Register<OpenMainMenuStep>(Lifetime.Transient);
        }
    }
}
