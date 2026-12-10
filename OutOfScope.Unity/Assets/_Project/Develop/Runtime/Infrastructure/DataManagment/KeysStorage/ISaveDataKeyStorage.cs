namespace _Project.Develop.Runtime.Infrastructure.DataManagment.KeysStorage
{
    public interface ISaveDataKeyStorage
    {
        string KeyFor<TData>() where TData : ISaveData;
    }
}
