using TMPro;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    public class CostElement : MonoBehaviour
    {
        public TMP_Text costText;
        public string textFormat;

        public void Init(CurrencyNameEnum currency, EBigInteger cost)
        {
            int currencyIcon = GameWallet.GetCurrencyIconIndex(currency);
            costText.text = string.Format(textFormat, currencyIcon, cost.ToRoundedString());
        }
    }
}