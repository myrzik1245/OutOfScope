using Newtonsoft.Json.Linq;
using System;

namespace _Project.Develop.Runtime.Infrastructure.DataManagment.Serializer.Migrations
{
    public interface ISaveMigration
    {
        Type DataType { get; }
        int FromVersion { get; }
        
        void Migrate(JObject data);
    }
}
