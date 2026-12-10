namespace _Project.Develop.Runtime.Infrastructure.DataManagment.Serializer
{
    public interface ISaveDataSerializer
    {
        string Serialize<TData>(TData data) where TData : ISaveData;
        TData Deserialize<TData>(string data) where TData : ISaveData;
    }
}
