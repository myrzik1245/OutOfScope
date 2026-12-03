using _Project.Develop.Runtime.Gameplay.Features.HoleFeature;
using _Project.Develop.Runtime.Utils.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;

namespace _Project.Develop.Runtime.Gameplay.Features.GenerationFeature
{
    public interface IHolesGeneration
    {
        UniTask<IEnumerable<IHole>> GenerateHolesAsync(CancellationToken cancellationToken, IProgress<CountProgress> progress = null);
    }
}
