using _Project.Develop.Runtime.Utils.Reactive.Event;

namespace _Project.Develop.Runtime.Infrastructure.ApplicationStatus
{
    public interface IApplicationLifecycleNotifier
    {
        IReadOnlyReactiveEvent Paused { get; }
        IReadOnlyReactiveEvent Quited { get; }
    }
}
