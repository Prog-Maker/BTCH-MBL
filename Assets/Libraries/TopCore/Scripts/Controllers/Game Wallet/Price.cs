using System;

namespace TopCore
{
    [Serializable]
    public class Price
    {
        public CurrencyNameEnum currency;
        public int amount;

        public Price(CurrencyNameEnum aCurrency, int aAmount)
        {
            currency = aCurrency;
            amount = aAmount;
        }
    }
}