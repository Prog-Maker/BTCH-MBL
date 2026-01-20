using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class PriceElement : MonoBehaviour
    {
        public Image iconImage;
        public TMP_Text priceText;
        public Color noMoneyColor = Color.red;

        public void Init(Sprite icon, string price, bool hasBalance)
        {
            iconImage.sprite = icon;
            priceText.text = hasBalance ? price : $"<color=#{noMoneyColor.ToHex()}>{price}";
        }
    }
}