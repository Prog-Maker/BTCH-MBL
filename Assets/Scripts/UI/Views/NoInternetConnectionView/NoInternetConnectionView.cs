using System;
using StandaloneHumster;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class NoInternetConnectionView : UIView
    {
        #region Events

        public event Action EventClose;
        public event Action EventRetry;

        #endregion Events

        #region Public Variables

        public SlidePanelElement slidePanel;

        public Button closeButton;
        public Button retryButton;

        #endregion Public Variables

        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            slidePanel.Show(instant);
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            slidePanel.Hide(instant);
        }

        #region Private Methods

        private void AddHandlers()
        {
            closeButton.onClick.AddListener(CloseHandler);
            retryButton.onClick.AddListener(RetryHandler);
        }

        private void RemoveHandlers()
        {
            closeButton.onClick.RemoveListener(CloseHandler);
            retryButton.onClick.RemoveListener(RetryHandler);
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventClose?.Invoke();
        }

        private void RetryHandler()
        {
            EventRetry?.Invoke();
        }

        #endregion Event Handlers
    }
}