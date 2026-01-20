using System;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class LobbyView : UIView
    {
        public event Action EventShowRankView;

        #region Public Variables

        public GameObject rankContainer;
        public Button rankButton;

        public CurrencyVariableUI[] currencies;

        [FormerlySerializedAs("DividerImage")] public Image dividerImage;
        public Image hammsterIconImage;
        public TMP_Text rankText;

        #endregion Public Variables

        #region Private Variables

        private GameNotificationUi[] _notifications;

        #endregion Private Variables

        protected override void Awake()
        {
            base.Awake();
            _notifications = GetComponentsInChildren<GameNotificationUi>();
        }

        #region Public Methods

        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            UpdateNotifications();
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
        }

        public void UpdateNotifications()
        {
            foreach (var notification in _notifications)
            {
                notification.UpdateState();
            }
        }

        public void SetRank(int rank,  Sprite hammsterIcon)
        {
            rankText.text = $"{ScriptLocalization.Labels.Rank} {rank}";
            hammsterIconImage.sprite = hammsterIcon;
        }
        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            rankButton.onClick.AddListener(ShowRankHandler);
        }

        private void RemoveHandlers()
        {
            rankButton.onClick.RemoveListener(ShowRankHandler);
        }

        #endregion Private Methods

        #region Event Handlers

        private void ShowRankHandler()
        {
            EventShowRankView?.Invoke();
        }

        #endregion Event Handlers


    }
}