using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment.DataProviders
{
    public interface IDataProvider
    {
        UniTask SaveAsync();
        UniTask LoadAsync(CancellationToken cancellationToken);
        UniTask<bool> ExistsAsync(CancellationToken cancellationToken);
        UniTask ResetAsync(CancellationToken cancellationToken);
    }
}
