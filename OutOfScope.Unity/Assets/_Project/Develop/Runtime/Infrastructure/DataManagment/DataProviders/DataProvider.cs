using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using System.Threading;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment.DataProviders
{
    public class DataProvider<TData> : IDataProvider where TData : ISaveData, new()
    {
        private readonly SaveLoadService _saveLoadService;
        private readonly IEnumerable<IDataHandler<TData>> _dataHandlers;

        private TData _data;
        private bool _isLoaded;

        public DataProvider(SaveLoadService saveLoadService, IEnumerable<IDataHandler<TData>> dataHandlers)
        {
            _saveLoadService = saveLoadService;
            _dataHandlers = dataHandlers;
        }

        public UniTask SaveAsync()
        {
            if (_isLoaded == false)
                return UniTask.CompletedTask;
            
            PullFromHandlers(_data);

            return _saveLoadService.SaveAsync(_data);
        }
        
        public async UniTask LoadAsync(CancellationToken cancellationToken)
        {
            (bool isLoaded, TData loadedData) = await _saveLoadService.TryLoadAsync<TData>(cancellationToken);
            
            _data = isLoaded ? loadedData : new TData();
            
            PushToHandlers(_data);
            
            _isLoaded = true;
        }

        public UniTask<bool> ExistsAsync(CancellationToken cancellationToken)
        {
            return _saveLoadService.ExistsAsync<TData>(cancellationToken);
        }

        public UniTask ResetAsync(CancellationToken cancellationToken)
        {
            _data = new TData();
            PushToHandlers(_data);
            _isLoaded = true;

            return SaveAsync();
        }
        
        private void PushToHandlers(TData data)
        {
            foreach (IDataHandler<TData> handler in _dataHandlers)
                handler.ReadFrom(data);
        }

        private void PullFromHandlers(TData data)
        {
            foreach (IDataHandler<TData> handler in _dataHandlers)
                handler.WriteTo(data);
        }
    }
}
