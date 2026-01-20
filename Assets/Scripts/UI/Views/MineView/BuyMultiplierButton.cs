using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class BuyMultiplierButton : MonoBehaviour
    {
        #region Inner Classes

        [Serializable]
        public class BuyMultiplierSetting
        {
            public BuyMultiplierValue buyMultiplier;
            public string text;
            public Sprite backSprite;
        }

        #endregion Inner Classes

        public event Action<BuyMultiplierValue> EventMultiplierChanged;

        public Button button;
        public Image back;
        public TMP_Text multiplierText;
        public BuyMultiplierSetting[] buyMultiplierSettings;
        public BuyMultiplierValue buyMultiplierValue { get; private set; }

        private int _multiplierIndex;

        private void Start()
        {
            SendChangeEvent();
            UpdateUI();
        }

        private void OnEnable()
        {
            button.onClick.AddListener(ButtonClickHandler);
        }

        private void OnDisable()
        {
            button.onClick.RemoveListener(ButtonClickHandler);
        }

        private void ButtonClickHandler()
        {
            _multiplierIndex++;
            if (_multiplierIndex >= buyMultiplierSettings.Length)
            {
                _multiplierIndex = 0;
            }

            UpdateUI();
            SendChangeEvent();
        }

        private void UpdateUI()
        {
            var buyMultiplierSetting = buyMultiplierSettings[_multiplierIndex];
            multiplierText.text = buyMultiplierSetting.text;
            back.sprite = buyMultiplierSetting.backSprite;
        }

        private void SendChangeEvent()
        {
            buyMultiplierValue = buyMultiplierSettings[_multiplierIndex].buyMultiplier;
            EventMultiplierChanged?.Invoke(buyMultiplierValue);
        }
    }
}