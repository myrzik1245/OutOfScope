using _Project.Develop.Runtime.Infrastructure.DataManagment;
using _Project.Develop.Runtime.Meta.Features.LevelsProgressionFeature;
using _Project.Develop.Runtime.Meta.Features.WalletFeature;

namespace _Project.Develop.Runtime.Meta.SaveData
{
    public class PlayerData : ISaveData
    {
        public LevelsData LevelsData;
        public WalletData WalletData;
    }
}
