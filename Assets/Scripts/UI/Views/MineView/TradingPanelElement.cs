using System.Collections.Generic;
using UnityEngine;

namespace StandaloneHumster
{
    public class TradingPanelElement : MonoBehaviour
    {
        public RectTransform container;
        public TradingSlotElement tradingSlotElementPrefab;

        private readonly List<TradingSlotElement> _tradingSlots = new();

        public void Init(CurrencyNameEnum[] currencies)
        {
            container.DestroyChildren();
            _tradingSlots.Clear();
            foreach (var currency in currencies)
            {
                var traidingSlotElement = Instantiate(tradingSlotElementPrefab, container);
                traidingSlotElement.Init(currency);
                _tradingSlots.Add(traidingSlotElement);
            }
        }

        public void ForceUpdatePrice()
        {
            foreach (var tradingSlot in _tradingSlots)
            {
                tradingSlot.ForceUpdatePrice();
            }
        }
    }
}