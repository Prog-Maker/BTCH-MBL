using System.Linq;
using Anthill.Inject;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     Шранилище валют и ресурсов в игре. Используется совместно с GameWallet
    /// </summary>
    [CreateAssetMenu(fileName = "GameWalletData", menuName = "Data/TopCore/GameWallet/GameWalletData")]
    public class GameWalletData : ScriptableObject, IInitializable
    {
        public CurrencyData[] currencies;
        public CurrencyData[] resources;
        public CurrencyData[] tempStorage;

        [Header("Settings")]
        public string priceStringFormat = "<sprite={0}>{1}";
        public string priceNoCurrencyStringFormat = "<sprite={0}><color=red>{1}</color>";

        public void Initialize()
        {
            AntInject.Inject(this);
        }

        public void ResetTempVariables()
        {
            foreach (var item in tempStorage)
            {
                item.ResetValue();
            }
        }

        public CurrencyData[] GetAllVariables()
        {
            return currencies.Concat(resources).Concat(tempStorage).ToArray();
        }
    }
}