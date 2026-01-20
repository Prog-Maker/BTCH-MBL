using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "TradeProgressionData", menuName = "Data/Game/Calculations/TradeProgressionData")]
    public class TradeProgressionData : ScriptableObject
    {
        public int basePrice = 2500;
        public int stepIncrease = 10;

        public EBigInteger GetCurrencyAmount(int tradeIndex)
        {
            EBigInteger amount = basePrice;
            for (int i = 0; i < tradeIndex; i++)
            {
                amount *= stepIncrease;
            }

            return amount;
        }

        public int GetEnergyBonus(CurrencyNameEnum currency, int tradeIndex)
        {
            switch (currency)
            {
                case CurrencyNameEnum.Btc:
                    return tradeIndex + 1;

                case CurrencyNameEnum.Ltc:
                    return tradeIndex * 2;

                case CurrencyNameEnum.Doge:
                    return tradeIndex * 3;
            }

            return 0;
        }

        public bool IsMaxTrade(int tradeIndex)
        {
            return false;
        }
    }
}