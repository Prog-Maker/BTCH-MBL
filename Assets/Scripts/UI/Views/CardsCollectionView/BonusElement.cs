using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class BonusElement : MonoBehaviour
    {
        public Image icon;
        public TextMeshProUGUI bonusCountText;

        public void SetText(string text) => bonusCountText.text = text;

        public void SetIcon(Image icon) => this.icon = icon;

        public void Init(Sprite iconSprite, string text)
        {
            bonusCountText.text = text;
            icon.sprite = iconSprite;
        }
    }
}
