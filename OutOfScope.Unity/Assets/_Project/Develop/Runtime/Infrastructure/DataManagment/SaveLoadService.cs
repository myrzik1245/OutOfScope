using _Project.Develop.Runtime.Infrastructure.DataManagment.KeysStorage;
using _Project.Develop.Runtime.Infrastructure.DataManagment.Repository;
using _Project.Develop.Runtime.Infrastructure.DataManagment.Serializer;
using Cysharp.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment
{
    public class SaveLoadService
    {
        private readonly ISaveDataSerializer _saveDataSerializer;
        private readonly ISaveDataKeyStorage _saveDataKeyStorage;
        private readonly ISaveDataRepository _saveDataRepository;

        private readonly Dictionary<string, UniTask> _keyTasks = new();

        public SaveLoadService(ISaveDataSerializer saveDataSerializer, ISaveDataKeyStorage saveDataKeyStorage, ISaveDataRepository saveDataRepository)
        {
            _saveDataSerializer = saveDataSerializer;
            _saveDataKeyStorage = saveDataKeyStorage;
            _saveDataRepository = saveDataRepository;
        }

        public async UniTask SaveAsync<TData>(TData data) where TData : ISaveData
        {

            string serializedData = _saveDataSerializer.Serialize(data);
            string dataKey = _saveDataKeyStorage.KeyFor<TData>();

            UniTask previousTask = _keyTasks.TryGetValue(dataKey, out UniTask task) ? task : UniTask.CompletedTask;

            _keyTasks[dataKey] = WriteAfterAsync(previousTask, dataKey, serializedData).Preserve();

            await _keyTasks[dataKey];
        }

        public async UniTask<(bool Loaded, TData Data)> TryLoadAsync<TData>(CancellationToken cancellationToken) where TData : ISaveData
        {
            string dataKey = _saveDataKeyStorage.KeyFor<TData>();

            (bool isLoaded, TData data) = await TryReadAsync<TData>(dataKey, cancellationToken);

            if (isLoaded)
                return (true, data);

            if (await _saveDataRepository.RestoreBackupAsync(dataKey) == false)
                return (false, default);
            
            Debug.LogWarning($"Save '{dataKey}' restored from backup");
            
            return await TryReadAsync<TData>(dataKey, cancellationToken);
        }

        public UniTask<bool> ExistsAsync<TData>(CancellationToken cancellationToken) where TData : ISaveData
        {
            string dataKey = _saveDataKeyStorage.KeyFor<TData>();

            return _saveDataRepository.ExistsAsync(dataKey, cancellationToken);
        }

        public async UniTask DeleteAsync<TData>(TData data) where TData : ISaveData
        {
            string dataKey = _saveDataKeyStorage.KeyFor<TData>();

            if (_keyTasks.TryGetValue(dataKey, out UniTask saveTask))
                await saveTask;

            await _saveDataRepository.DeleteAsync(dataKey);
        }

        private async UniTask<(bool IsLoaded, TData Data)> TryReadAsync<TData>(string key, CancellationToken cancellationToken) where TData : ISaveData
        {
            string data = await _saveDataRepository.ReadAsync(key, cancellationToken);

            if (data == null)
                return (false, default);

            try
            {
                return (true, _saveDataSerializer.Deserialize<TData>(data));
            }
            catch (Exception e) when (e is not IncompatibleSaveException)
            {
                Debug.LogError($"Save '{key}' is corrupted: {data}");

                return (false, default);
            }
        }

        private async UniTask WriteAfterAsync(UniTask previous, string key, string data)
        {
            try
            {
                await previous;
            }
            catch
            {
            }

            await _saveDataRepository.WriteAsync(key, data);
        }
    }
}
