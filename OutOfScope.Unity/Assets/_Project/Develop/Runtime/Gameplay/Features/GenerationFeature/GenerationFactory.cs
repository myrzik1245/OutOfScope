using _Project.Develop.Runtime.Infrastructure.AssetsManagment;
using _Project.Develop.Runtime.Infrastructure.PrefabsManagment;
using System;

namespace _Project.Develop.Runtime.Gameplay.Features.GenerationFeature
{
    public class GenerationFactory
    {
        private readonly IInstantiator _instantiator;
        private readonly IAssetsLoader _assetsLoader;

        public GenerationFactory(IInstantiator instantiator, IAssetsLoader assetsLoader)
        {
            _instantiator = instantiator;
            _assetsLoader = assetsLoader;
        }

        public IHolesGeneration Create(HolesGenerationConfig config)
        {
            switch (config)
            {
                case GridHolesGenerationConfig gridHolesGenerationConfig:
                    return CreateGridHolesGeneration(gridHolesGenerationConfig);

                default:
                    throw new NotSupportedException(nameof(config));
            }
        }

        private GridHolesGeneration CreateGridHolesGeneration(GridHolesGenerationConfig config)
        {
            return new GridHolesGeneration(
                _instantiator,
                _assetsLoader,
                config.PrefabPath,
                config.Rows,
                config.Columns,
                config.Spacing);
        }
    }
}
