using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class IndustryElement : MonoBehaviour
    {
        public Color disabledColor = Color.gray;
        public Image iconImage;
        public TMP_Text costText;

        public void Init(Sprite icon, string itemName, bool isDisabled)
        {
            iconImage.sprite = icon;
            costText.text = itemName;
            iconImage.color = isDisabled ? disabledColor : Color.white;
            costText.color = isDisabled ? disabledColor : Color.white;
        }
    }
}