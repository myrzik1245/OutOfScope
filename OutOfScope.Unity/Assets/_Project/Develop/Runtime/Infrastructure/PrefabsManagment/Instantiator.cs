using _Project.Develop.Runtime.Infrastructure.AssetsManagment;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.PrefabsManagment
{
    public class Instantiator : IInstantiator
    {
        private readonly IAssetsLoader _assetsLoader;
        private readonly IObjectResolver _objectResolver;

        public Instantiator(IAssetsLoader assetsLoader, IObjectResolver objectResolver)
        {
            _assetsLoader = assetsLoader;
            _objectResolver = objectResolver;
        }

        public async UniTask<T> InstantiateByPathAsync<T>(string prefabPath, CancellationToken cancellationToken, Vector3 position = default, Quaternion rotation = default, Transform parent = null) where T : MonoBehaviour
        {
            T prefab = await _assetsLoader.LoadAsync<T>(prefabPath, cancellationToken);
            
            return InstantiateByPrefab(prefab, position, rotation, parent);
        }

        public T InstantiateByPrefab<T>(T prefab, Vector3 position = default, Quaternion rotation = default, Transform parent = null) where T : MonoBehaviour
        {
            return _objectResolver.Instantiate(prefab, position, rotation, parent);
        }
    }
}
