using VContainer;

namespace _Project.Develop.Runtime.Infrastructure.Flow
{
    public class FlowStepsFactory
    {
        private readonly IObjectResolver _objectResolver;

        public FlowStepsFactory(IObjectResolver objectResolver)
        {
            _objectResolver = objectResolver;
        }

        public TStep Create<TStep>() where TStep : IFlowStep
        {
            return _objectResolver.Resolve<TStep>();
        }
    }
}
