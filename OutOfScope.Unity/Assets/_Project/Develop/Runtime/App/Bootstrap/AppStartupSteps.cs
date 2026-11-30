using _Project.Develop.Runtime.Infrastructure.ConfigsManagment;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Meta.Features.LevelsProgressionFeature;
using _Project.Develop.Runtime.Meta.Features.WalletFeature;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.App.Bootstrap
{
    public class AppStartupSteps
    {
        private readonly FlowStepsFactory _flowStepsFactory;

        public AppStartupSteps(FlowStepsFactory flowStepsFactory)
        {
            _flowStepsFactory = flowStepsFactory;
        }

        public IReadOnlyList<IFlowStep> Build() => new IFlowStep[]
        {
            _flowStepsFactory.Create<LoadConfigsStep>(),
            _flowStepsFactory.Create<InitializeWalletStep>(),
            _flowStepsFactory.Create<InitializeLevelsProgressionStep>(),
            _flowStepsFactory.Create<OpenMainMenuStep>(),
        };
    }
}
