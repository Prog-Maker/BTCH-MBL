using System;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore.UI
{
    public class NavigationView : UIView
    {
        public event Action<int> EventTabChanged;

    #region Public Variables

        public NavigationTab[] tabs;
        public bool useChangeTabAnimation;
        [ShowIf("useChangeTabAnimation")] public RectTransform activeTabLine;
        [ShowIf("useChangeTabAnimation")] public RectTransform activeTabIndicator;
        [ShowIf("useChangeTabAnimation")] public TweenSettings activeElementsTween;

        #endregion Public Variables

        #region Private Variables

        private int _activeTab;
        private GameNotificationUi[] _notifications;

        #endregion Private Variables

        protected override void Awake()
        {
            base.Awake();
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].SetIndex(i);
            }

            _notifications = GetComponentsInChildren<GameNotificationUi>();
        }

        private void Start()
        {
            UpdateNotificationsStates();
        }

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

        public void ActivateTab(int index, bool instant = false)
        {
            _activeTab = index;
            for (int i = 0; i < tabs.Length; i++)
            {
                tabs[i].Activate(i == index, instant);
            }
            var activeTab = tabs[index];
            if (!useChangeTabAnimation)
            {
                return;
            }
            if (index < 0 || index >= tabs.Length)
            {
                activeTabLine.gameObject.SetActive(false);
                activeTabIndicator.gameObject.SetActive(false);
                return;
            }

            activeTabLine.gameObject.SetActive(true);
            activeTabIndicator.gameObject.SetActive(true);

            activeTabLine.DOKill();
            activeTabIndicator.DOKill();
            if (instant)
            {
                activeTabLine.position = activeTab.linePosition.position;
                activeTabIndicator.position = activeTab.indicatorPosition.position;
                activeTabLine.sizeDelta = new Vector2(activeTab.linePosition.rect.width, activeTab.linePosition.rect.height);
            }
            else
            {
                activeTabLine.DOMove(activeTab.linePosition.position, activeElementsTween.duration).SetEase(activeElementsTween.ease);
                activeTabLine.DOSizeDelta(new Vector2(activeTab.linePosition.rect.width, activeTab.linePosition.rect.height), activeElementsTween.duration).SetEase(activeElementsTween.ease);

                activeTabIndicator.DOMove(activeTab.indicatorPosition.position, activeElementsTween.duration).SetEase(activeElementsTween.ease);
                activeTabIndicator.DOSizeDelta(new Vector2(activeTab.indicatorPosition.rect.width, activeTab.indicatorPosition.rect.height), activeElementsTween.duration).SetEase(activeElementsTween.ease);
            }
        }

        public void SetTabLabel(int tabIndex, string text)
        {
            tabs[tabIndex].SetLabelText(text);
        }

        public void LockTab(int tabIndex, bool value, int unlockLevel)
        {
            tabs[tabIndex].SetLocked(value, unlockLevel);
        }

        public void LockTab(int tabIndex, bool value, string label)
        {
            tabs[tabIndex].SetLocked(value, label);
        }

        public bool IsTabLocked(int tabIndex)
        {
            return tabs[tabIndex].isLocked;
        }

        public void UpdateNotificationsStates()
        {
            foreach (var notification in _notifications)
            {
                notification.UpdateState();
            }
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            foreach (var toggle in tabs)
            {
                toggle.EventClick += TabChangeHandler;
            }
        }

        private void RemoveHandlers()
        {
            foreach (var toggle in tabs)
            {
                toggle.EventClick -= TabChangeHandler;
            }
        }

        #endregion Private Methods

        #region Event Handlers

        private void TabChangeHandler(int tabIndex)
        {
            bool isActiveTab = _activeTab == tabIndex;
            if (!isActiveTab)
            {
                ActivateTab(tabIndex);
            }

            EventTabChanged?.Invoke(tabIndex);
        }

        #endregion Event Handlers
    }
}