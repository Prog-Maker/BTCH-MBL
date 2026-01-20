using System;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class CardsSortButton : MonoBehaviour
    {
        public Action<SortCardsType> EventClick; 
        
        public SortCardsType sortCardsType;

        public Button button;
        public Image hightLightImage;

        private void OnEnable()
        {
            button.onClick.AddListener(ClickHandler);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(ClickHandler);
        }

        public void SetActiveState(bool value)
        {
            hightLightImage.enabled = value;
        }

        private void ClickHandler()
        {
            EventClick?.Invoke(sortCardsType);
        }
    }

    public enum SortCardsType
    {
        None = 0,
        Rarity = 1,
        Generator = 2, 
        Upgrade = 3,
    }
}