using _Project.Develop.Runtime.Infrastructure.AssetsManagment;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Gameplay.Features.HoleFeature
{
    public class HolesFactory : IHolesFactory
    {
        private readonly IAssetsLoader _assetsLoader;
        private readonly IObjectResolver _objectResolver;

        public HolesFactory(IAssetsLoader assetsLoader, IObjectResolver objectResolver)
        {
            _assetsLoader = assetsLoader;
            _objectResolver = objectResolver;
        }

        public async UniTask<IHole> Create(string prefabPath, Vector3 position, CancellationToken cancellationToken, Transform parent = null)
        {
            Hole prefab = await _assetsLoader.LoadAsync<Hole>(prefabPath, cancellationToken);
            Hole instance = _objectResolver.Instantiate(prefab, parent);
            instance.transform.position = position;

            return instance;
        }
    }
}