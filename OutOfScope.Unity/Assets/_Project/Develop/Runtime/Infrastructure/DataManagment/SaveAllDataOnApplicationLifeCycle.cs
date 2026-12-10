using _Project.Develop.Runtime.Infrastructure.ApplicationStatus;
using _Project.Develop.Runtime.Infrastructure.DataManagment.DataProviders;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using UnityEngine;
using VContainer.Unity;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment
{
    public class SaveAllDataOnApplicationLifeCycle : IInitializable, IDisposable
    {
        private readonly IApplicationLifecycleNotifier _applicationLifecycleNotifier;
        private readonly IEnumerable<IDataProvider> _dataProviders;
        private readonly List<IDisposable> _subscriptions = new();

        public SaveAllDataOnApplicationLifeCycle(IApplicationLifecycleNotifier applicationLifecycleNotifier, IEnumerable<IDataProvider> dataProviders)
        {
            _applicationLifecycleNotifier = applicationLifecycleNotifier;
            _dataProviders = dataProviders;
        }

        public void Initialize()
        {
            _subscriptions.Add(_applicationLifecycleNotifier.Paused.Subscribe(SaveAllData));
            _subscriptions.Add(_applicationLifecycleNotifier.Quited.Subscribe(SaveAllData));
        }

        public void Dispose()
        {
            foreach (IDisposable subscription in _subscriptions)
                subscription.Dispose();
            
            _subscriptions.Clear();
        }

        private void SaveAllData()
        {
            Debug.Log("Auto save...");
            
            foreach (IDataProvider dataProvider in _dataProviders)
                dataProvider.SaveAsync().Forget();
        }
    }
}
