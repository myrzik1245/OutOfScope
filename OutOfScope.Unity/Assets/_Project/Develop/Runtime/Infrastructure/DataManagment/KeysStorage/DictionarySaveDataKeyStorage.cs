using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment.KeysStorage
{
    public class DictionarySaveDataKeyStorage : ISaveDataKeyStorage
    {
        private readonly IReadOnlyDictionary<Type, string> _keysMap;

        public DictionarySaveDataKeyStorage(IReadOnlyDictionary<Type, string> keysMap)
        {
            _keysMap = keysMap;
        }

        public string KeyFor<TData>() where TData : ISaveData
        {
            if (_keysMap.TryGetValue(typeof(TData), out string key) == false)
                throw new InvalidOperationException($"Save data key for {typeof(TData).Name} not found.)");
            
            return key;
        }
    }
}
