using _Project.Develop.Runtime.Infrastructure.ConfigsManagment;
using _Project.Develop.Runtime.Infrastructure.DataManagment.DataProviders;
using _Project.Develop.Runtime.Meta.Features.WalletFeature.Slot;
using _Project.Develop.Runtime.Meta.SaveData;
using System;
using System.Collections.Generic;

namespace _Project.Develop.Runtime.Meta.Features.WalletFeature
{
    public class PlayerWallet : Wallet, IDataHandler<PlayerData>
    {
        private readonly ConfigsProviderService _configsProviderService;

        public PlayerWallet(ConfigsProviderService configsProviderService)
        {
            _configsProviderService = configsProviderService;
        }

        public void ReadFrom(PlayerData data)
        {
            if (data.WalletData == null)
            {
                InitializeFromConfig();
                return;
            }

            if (data.WalletData.Slots == null)
            {
                InitializeFromConfig();
                return;
            }

            Dictionary<CurrencyType, int> balances = new();

            foreach (WalletSlotData slotData in data.WalletData.Slots)
            {
                if (slotData == null || Enum.IsDefined(typeof(CurrencyType), slotData.Type) == false || slotData.Amount < 0)
                    continue;

                balances[slotData.Type] = slotData.Amount;
            }

            RestoreBalances(balances);
        }

        public void WriteTo(PlayerData data)
        {
            List<WalletSlotData> slots = new();

            foreach (IReadOnlyWalletSlot slot in Slots)
            {
                slots.Add(new WalletSlotData
                {
                    Type = slot.CurrencyType,
                    Amount = slot.Amount.Value,
                });
            }

            data.WalletData = new WalletData { Slots = slots };
        }

        private void InitializeFromConfig()
        {
            Dictionary<CurrencyType, int> balances = new();

            foreach (WalletSlotConfigData slotData in _configsProviderService.Get<WalletStartConfig>().StartSlotData)
            {
                if (balances.TryGetValue(slotData.Type, out int currentAmount))
                    balances[slotData.Type] = currentAmount + slotData.Amount;
                else
                    balances[slotData.Type] = slotData.Amount;
            }

            RestoreBalances(balances);
        }
    }
}
