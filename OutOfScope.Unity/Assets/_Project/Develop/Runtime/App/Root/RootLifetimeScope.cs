using _Project.Develop.Runtime.App.Navigation;
using _Project.Develop.Runtime.Infrastructure.ApplicationStatus;
using _Project.Develop.Runtime.Infrastructure.AssetsManagment;
using _Project.Develop.Runtime.Infrastructure.ConfigsManagment;
using _Project.Develop.Runtime.Infrastructure.ConfigsManagment.Loaders;
using _Project.Develop.Runtime.Infrastructure.CoroutineManagment;
using _Project.Develop.Runtime.Infrastructure.DataManagment;
using _Project.Develop.Runtime.Infrastructure.DataManagment.DataProviders;
using _Project.Develop.Runtime.Infrastructure.DataManagment.KeysStorage;
using _Project.Develop.Runtime.Infrastructure.DataManagment.Repository;
using _Project.Develop.Runtime.Infrastructure.DataManagment.Serializer;
using _Project.Develop.Runtime.Infrastructure.DataManagment.Serializer.Migrations;
using _Project.Develop.Runtime.Infrastructure.Flow;
using _Project.Develop.Runtime.Infrastructure.InputService.Keyboard;
using _Project.Develop.Runtime.Infrastructure.PrefabsManagment;
using _Project.Develop.Runtime.Infrastructure.ProcessManagment;
using _Project.Develop.Runtime.Infrastructure.SceneManagment;
using _Project.Develop.Runtime.Infrastructure.SceneTransitions;
using _Project.Develop.Runtime.Meta.Features.LevelsFeature;
using _Project.Develop.Runtime.Meta.Features.LevelsProgressionFeature;
using _Project.Develop.Runtime.Meta.Features.WalletFeature;
using _Project.Develop.Runtime.Meta.SaveData;
using System;
using System.Collections.Generic;
using VContainer;
using VContainer.Unity;

namespace _Project.Develop.Runtime.App.Root
{
    public class RootLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            RegisterConfigsLoaders(builder);
            RegisterSaveDataKeys(builder);
            
            builder.Register<SceneNavigation>(Lifetime.Singleton);
            builder.Register<SceneTransitionService>(Lifetime.Singleton);
            builder.Register<ProcessFactory>(Lifetime.Singleton);
            builder.Register<ConfigsProviderService>(Lifetime.Singleton);
            builder.Register<FlowRunner>(Lifetime.Singleton);
            builder.Register<SaveLoadService>(Lifetime.Singleton);
            
            builder.Register<ISceneLoader, SceneLoader>(Lifetime.Singleton);
            builder.Register<IAssetsLoader, ResourcesAssetsLoader>(Lifetime.Singleton);
            builder.Register<IInstantiator, Instantiator>(Lifetime.Singleton);
            builder.Register<ISaveDataSerializer, JsonSaveDataSerializer>(Lifetime.Singleton);
            builder.Register<ISaveDataRepository, LocalSaveDataRepository>(Lifetime.Singleton);
            builder.Register<ISaveMigrator, SaveMigrator>(Lifetime.Singleton);
            
            builder.Register<KeyboardInput>(Lifetime.Singleton).AsImplementedInterfaces();
            
            builder.Register<LevelsProgressionService>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<PlayerWallet>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            builder.Register<DataProvider<PlayerData>>(Lifetime.Singleton).AsImplementedInterfaces().AsSelf();
            
            builder.Register<ScenesService>(Lifetime.Singleton)
                .WithParameter("bufferSceneKey", "Empty").AsImplementedInterfaces().AsSelf();

            builder.RegisterComponentOnNewGameObject<CoroutinePerformer>(Lifetime.Singleton).As<ICoroutinePerformer>();
            builder.RegisterComponentOnNewGameObject<ApplicationLifecycleNotifier>(Lifetime.Singleton).As<IApplicationLifecycleNotifier>();
            
            builder.RegisterEntryPoint<SaveAllDataOnApplicationLifeCycle>();
        }

        private void RegisterConfigsLoaders(IContainerBuilder builder)
        {
            builder.Register<IConfigsLoader, AssetsConfigsLoader>(Lifetime.Singleton)
                .WithParameter("configPaths", new Dictionary<Type, string>
                {
                    { typeof(SceneNavigationConfig), "Configs/Core/SceneNavigationConfig" },
                    { typeof(LevelsConfig), "Configs/Meta/Levels/LevelsConfig" },
                    { typeof(WalletStartConfig), "Configs/Meta/WalletStartConfig" },
                });
        }

        private void RegisterSaveDataKeys(IContainerBuilder builder)
        {
            builder.Register<ISaveDataKeyStorage, DictionarySaveDataKeyStorage>(Lifetime.Singleton)
                .WithParameter<IReadOnlyDictionary<Type, string>>(new Dictionary<Type, string>()
            {
                [typeof(PlayerData)] = "PlayerData",
            });
        }
    }
}
