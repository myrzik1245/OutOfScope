using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.PrefabsManagment
{
    public interface IInstantiator
    {
        UniTask<T> InstantiateByPathAsync<T>(string prefabPath, CancellationToken cancellationToken, Vector3 position = default, Quaternion rotation = default, Transform parent = null) where T : MonoBehaviour;
        T InstantiateByPrefab<T>(T prefab, Vector3 position = default, Quaternion rotation = default, Transform parent = null) where T : MonoBehaviour;
    }
}
