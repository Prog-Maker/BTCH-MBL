using System;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class ArrowButton : MonoBehaviour
    {
        public event Action EventClick;

        public Button button;
        public Image backImage;
        public Image arrowImage;
        public float backImageEnabledAlpha = 0.3f;
        public float arrowImageDisabledAlpha = 0.25f;

        private void OnEnable()
        {
            button.onClick.AddListener(ClickHandler);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(ClickHandler);
        }

        public void SetInteractable(bool value)
        {
            button.interactable = value;
            backImage.SetAlpha(value ? backImageEnabledAlpha : 0f);
            arrowImage.SetAlpha(value ? 1f : arrowImageDisabledAlpha);
        }

        private void ClickHandler()
        {
            EventClick?.Invoke();
        }
    }
}