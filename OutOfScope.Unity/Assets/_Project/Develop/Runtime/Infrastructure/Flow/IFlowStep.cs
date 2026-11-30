using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.Flow
{
    public interface IFlowStep
    {
        string Name { get; }
        UniTask ExecuteAsync(CancellationToken cancellationToken);
    }
}
