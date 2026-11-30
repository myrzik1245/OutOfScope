using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.HoleFeature
{
    public interface IHolesFactory
    {
        UniTask<IHole> Create(string prefabPath, Vector3 position, CancellationToken cancellationToken, Transform parent = null);
    }
}
