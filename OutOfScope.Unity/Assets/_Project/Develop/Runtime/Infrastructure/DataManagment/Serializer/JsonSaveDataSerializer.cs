using _Project.Develop.Runtime.Infrastructure.DataManagment.Serializer.Migrations;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using Newtonsoft.Json.Linq;
using System;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment.Serializer
{
    public class JsonSaveDataSerializer : ISaveDataSerializer
    {
        private readonly ISaveMigrator _saveMigrator;
        
        private readonly JsonSerializerSettings _settings = new()
        {
            Formatting = Formatting.Indented,
            Converters = {new StringEnumConverter()},
            MissingMemberHandling = MissingMemberHandling.Error,
        };

        public JsonSaveDataSerializer(ISaveMigrator saveMigrator)
        {
            _saveMigrator = saveMigrator;
        }

        public string Serialize<TData>(TData data) where TData : ISaveData
        {
            SaveFile saveFile = new()
            {
                Version = _saveMigrator.CurrentVersion<TData>(),
                Data = JObject.FromObject(data, JsonSerializer.Create(_settings))
            };

            return JsonConvert.SerializeObject(saveFile, _settings);
        }

        public TData Deserialize<TData>(string data) where TData : ISaveData
        {
            SaveFile saveFile = JsonConvert.DeserializeObject<SaveFile>(data, _settings);

            if (saveFile?.Version == null || saveFile.Data == null)
                throw new FormatException();

            int version = saveFile.Version.Value;

            try
            {
                _saveMigrator.Migrate<TData>(saveFile.Data, version);
                
                return saveFile.Data.ToObject<TData>(JsonSerializer.Create(_settings));
            }
            catch (Exception e) when(e is not IncompatibleSaveException)
            {
                throw new IncompatibleSaveException($"Save {typeof(TData).Name} of version {version} can't be read by this build.", e);
            }
        }

        private class SaveFile
        {
            public int? Version;
            public JObject Data;
        }
    }
}
