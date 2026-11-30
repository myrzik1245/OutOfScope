using _Project.Develop.Runtime.Infrastructure.Flow;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.App.Gameplay
{
    public class GameplayStartupSteps
    {
        private readonly FlowStepsFactory _flowStepsFactory;

        public GameplayStartupSteps(FlowStepsFactory flowStepsFactory)
        {
            _flowStepsFactory = flowStepsFactory;
        }

        public IReadOnlyList<IFlowStep> Build() => new IFlowStep[]
        {
            _flowStepsFactory.Create<CreateGameplayHolesStep>(),
            _flowStepsFactory.Create<InitializeBoardStep>(),
        };
    }
}
