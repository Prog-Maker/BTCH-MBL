using StandaloneHumster;
using System;
using TMPro;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class MetafarmPromoView : UIView
    {
        #region Events
        public event Action EventClaimButtonClick;
        #endregion

        #region Public Variables
        public TextMeshProUGUI descriptionText;
        public TextMeshProUGUI countText;
        public TextMeshProUGUI promoCodeText;
        public TextMeshProUGUI vipText;

        public Button claimButton;

        public string textPrefix;

        #endregion Public Variables

        #region Private Variables
        private MetafarmData _metafarmData; 
        #endregion

        #region Public Methods
        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            SetDescriptionText();
            SetCountEarnText();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
        }

        public MetafarmPromoView SetMetafarmData(MetafarmData metafarmData) 
        {
            _metafarmData = metafarmData;
            return this;
        }

        public void ShowVip(bool show)
        {
            vipText.gameObject.SetActive(show);
        }
        #endregion

        #region Private Methods
        private void AddHandlers() 
        {
            claimButton.onClick.AddListener(ClaimButtonClickHandler);
        }

        private void RemoveHandlers()
        {
            claimButton.onClick.RemoveListener(ClaimButtonClickHandler);
        }

        private void SetCountEarnText()
        {
            string localizedText = LocWrapper.GetTranslation("Metafarm/eachlaunch");
            string text = $"{textPrefix}{_metafarmData.currentHksCount}/{localizedText}";
            countText.SetText(text);
        }

        private void SetDescriptionText()
        {
            string rank = LocWrapper.GetTranslation("Labels/Rank");
            string reached = LocWrapper.GetTranslation("Metafarm/Reached");
            descriptionText.SetText($"{rank} {_metafarmData.playerRank} {reached}".ToUpper());
        }

        #endregion Private Methods

        #region Event Handlers
        private void ClaimButtonClickHandler()
        {
            EventClaimButtonClick?.Invoke();
        } 
        #endregion
    }
}