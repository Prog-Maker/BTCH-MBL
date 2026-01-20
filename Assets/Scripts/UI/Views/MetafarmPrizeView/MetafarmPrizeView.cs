using StandaloneHumster;
using System;
using TMPro;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class MetafarmPrizeView : UIView
    {
        #region Events
        public event Action EventTakePrizeClick;
        #endregion

        private MetafarmData _metafarmData;

        #region Public Variables

        public Button takePrizeButton;
        public TextMeshProUGUI coinsText;

        #endregion Public Variables

        #region Public Methods
        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);

            UpdateView();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
        }

        public MetafarmPrizeView SetData(MetafarmData metafarmData)
        {
            _metafarmData = metafarmData;
            return this;
        }
        #endregion

        #region Private Methods

        private void AddHandlers()
        {
            takePrizeButton.onClick.AddListener(TakePrizeHandler);
        }

        private void RemoveHandlers()
        {
            takePrizeButton.onClick.RemoveListener(TakePrizeHandler);
        }

        private void UpdateView()
        {
            coinsText.SetText(_metafarmData.currentHksCount.ToString());
        }

        #endregion Private Methods

        #region Event Handlers
        private void TakePrizeHandler()
        {
            EventTakePrizeClick?.Invoke();
        }
        #endregion
    }
}