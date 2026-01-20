using System;

namespace TopCore.UI
{
    public class OfferBoxView : UIView
    {
        #region Events

        public event Action<string> EventClick;

        #endregion Events

        #region Public Variables

        public OfferBox offerBox;

        #endregion Public Variables

        #region Public Methods

        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            offerBox.EventClick += ClickHandler;
        }

        private void RemoveHandlers()
        {
            offerBox.EventClick -= ClickHandler;
        }

        #endregion Private Methods

        #region Event Handlers

        private void ClickHandler(string storeProductId)
        {
            EventClick?.Invoke(storeProductId);
        }

        #endregion Event Handlers
    }
}