using Cysharp.Threading.Tasks;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.SceneTransitions
{
    public interface ISceneBootstrap
    {
        UniTask InitializeAsync(CancellationToken cancellationToken);
        void Run();
    }
}
