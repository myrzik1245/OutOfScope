using _Project.Develop.Runtime.Gameplay.Features.HoleFeature;
using _Project.Develop.Runtime.Infrastructure.AssetsManagment;
using _Project.Develop.Runtime.Infrastructure.PrefabsManagment;
using _Project.Develop.Runtime.Utils.Progress;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _Project.Develop.Runtime.Gameplay.Features.GenerationFeature
{
    public class GridHolesGeneration : IHolesGeneration
    {
        private readonly IInstantiator _instantiator;
        private readonly IAssetsLoader _assetsLoader;
        private readonly string _prefabPath;
        private readonly int _rows;
        private readonly int _columns;
        private readonly Vector2 _spacing;

        public GridHolesGeneration(IInstantiator instantiator, IAssetsLoader assetsLoader, string prefabPath, int rows, int columns, Vector2 spacing)
        {
            _instantiator = instantiator;
            _assetsLoader = assetsLoader;
            _prefabPath = prefabPath;
            _rows = rows;
            _columns = columns;
            _spacing = spacing;
        }

        public async UniTask<IEnumerable<IHole>> GenerateHolesAsync(CancellationToken cancellationToken, IProgress<CountProgress> progress = null)
        {
            List<Hole> holes = new(_rows * _columns);

            Hole prefab = await _assetsLoader.LoadAsync<Hole>(_prefabPath, cancellationToken);

            int total = _rows * _columns;
            int current = 0;

            try
            {
                for (int row = 0; row < _rows; row++)
                {
                    for (int column = 0; column < _columns; column++)
                    {
                        cancellationToken.ThrowIfCancellationRequested();

                        float x = (column - (_columns - 1) / 2f) * _spacing.x;
                        float z = ((_rows - 1) / 2f - row) * _spacing.y;
                        Vector3 position = new(x, 0f, z);

                        Hole hole = _instantiator.InstantiateByPrefab(prefab, position);

                        holes.Add(hole);

                        current++;
                        progress?.Report(new CountProgress(current, total));

                        await UniTask.NextFrame(cancellationToken: cancellationToken);
                    }
                }
            }
            catch(OperationCanceledException)
            {
                foreach (Hole hole in holes)
                    Object.Destroy(hole.gameObject);

                throw;
            }

            return holes;
        }
    }
}
