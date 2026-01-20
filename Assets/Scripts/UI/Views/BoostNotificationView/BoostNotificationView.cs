using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class BoostNotificationView : UIView
    {
        #region Events

        public event Action EventClick;

        #endregion Events

        #region Public Variables

        public Button openButton;

        public GameObject timerBlock;
        public GameObject tooltipBlock;
        [FormerlySerializedAs("unlimitBlock")] public GameObject vipPanel;

        public TextMeshProUGUI timerText;
        public float timerUpdateInterval;

        #endregion Public Variables

        private BoostData _boostData;

        #region Public Methods

        public BoostNotificationView Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            //StartCoroutine(UpdateTimerTextCoroutine());
            return this;
        }

        public BoostNotificationView Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            return this;
        }

        public void SetBoostData(BoostData boostData)
        {
            _boostData = boostData;
        }

        public void ShowTooltip(bool isShown)
        {
            tooltipBlock.SetActive(isShown);
        }

        public void ShowTimer(bool isShow)
        {
            timerBlock.SetActive(isShow);
        }

        public void ShowVipPanel(bool isShow)
        {
            vipPanel.SetActive(isShow);
        }

        public void UpdateTimerText()
        {
            timerText.text = _boostData.GetLastTimeString();
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            openButton.onClick.AddListener(ClickHandler);
        }

        private void RemoveHandlers()
        {
            openButton.onClick.RemoveAllListeners();
        }

        //private IEnumerator UpdateTimerTextCoroutine()
        //{
        //    while (IsVisible || IsShowing)
        //    {
        //        yield return new WaitForSeconds(timerUpdateInterval);
        //        UpdateTimerText();
        //    }
        //}

        #endregion Private Methods

        #region Event Handlers

        private void ClickHandler()
        {
            EventClick?.Invoke();
        }

        #endregion Event Handlers
    }
}