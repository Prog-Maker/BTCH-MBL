using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class StoreContentItemUI : MonoBehaviour
    {
        public TMP_Text titleText;
        public Image iconImage;
        public RectAnimator rectAnimator;
        public RectTransform animatedRect;

        public StoreContentItemUI Prepare(string title, Sprite icon)
        {
            rectAnimator.Prepare(animatedRect);
            animatedRect.gameObject.SetActive(false);
            titleText.text = title;
            titleText.alpha = 1f;
            iconImage.sprite = icon;
            iconImage.gameObject.SetActive(true);
            return this;
        }

        public void Show(float delay)
        {
            rectAnimator.Show(animatedRect, delay);
        }
    }
}