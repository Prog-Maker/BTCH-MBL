using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class CollectNodeElement : MonoBehaviour
    {
        public event Action EventClick;

        public TMP_Text amountText;
        public string textFormat = "<sprite=4> {0}";
        public Button button;
        public bool isVisible => gameObject.activeSelf;

        private void OnEnable()
        {
            button.onClick.AddListener(ClickHandler);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(ClickHandler);
        }

        public void Show()
        {
            gameObject.SetActive(true);
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }

        public void SetNodeAmount(EBigInteger amount)
        {
            if (amount > 0)
            {
                Show();
                amountText.text = string.Format(textFormat, amount.ToRoundedString());
            }
            else
            {
                Hide();
            }
        }

        #region Event Handlers

        private void ClickHandler()
        {
            EventClick?.Invoke();
        }

        #endregion Event Handlers
    }
}