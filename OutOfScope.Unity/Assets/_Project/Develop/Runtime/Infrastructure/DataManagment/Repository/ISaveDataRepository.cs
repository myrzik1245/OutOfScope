using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment.Repository
{
    public interface ISaveDataRepository
    {
        UniTask WriteAsync(string key, string data);
        UniTask<string> ReadAsync(string key, CancellationToken cancellationToken);
        UniTask DeleteAsync(string key);
        UniTask<bool> ExistsAsync(string key, CancellationToken cancellationToken);
        UniTask<bool> RestoreBackupAsync(string key);
    }
}
