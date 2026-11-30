using _Project.Develop.Runtime.Utils.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

namespace _Project.Develop.Runtime.Gameplay.Features.HoleFeature
{
    public interface IHoleContainer : IReadOnlyHoleContainer
    {
        UniTask CreateHolesAsync(CancellationToken cancellationToken, IProgress<CountProgress> progress = null);
    }
}
