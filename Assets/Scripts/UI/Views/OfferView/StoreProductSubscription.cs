using System;
using Anthill.Inject;
using I2.Loc;
using StandaloneHumster;
using TMPro;
using TopCore;
using TopCore.UI;
using UnityEngine;
using UnityEngine.UI;

namespace StoreOffer
{
    public class StoreProductSubscription : MonoBehaviour
    {
        public GameObject subscribePanel;
        public GameObject unsubscribePanel;
        public Button unsubscribeButton;
        public GameObject pricePanel;
        public GameObject activePanel;
        public GameObject canceledPanel;
        public TMP_Text canceledText;
        [Inject] private GameIapManager _gameIapManager;
        private StoreProductUi _productUi;


        private void Awake()
        {
            this.InjectMono();
            _productUi = GetComponent<StoreProductUi>();
        }

        private void OnEnable()
        {
            unsubscribeButton.onClick.AddListener(UnsubscribeHandler);
            _productUi.EventDataUpdated += UpdateState;
            UpdateState();
        }



        private void OnDisable()
        {
            unsubscribeButton.onClick.RemoveListener(UnsubscribeHandler);
            _productUi.EventDataUpdated -= UpdateState;
        }

        private void UnsubscribeHandler()
        {
            _gameIapManager.Unsubscribe();
        }

        private async void UpdateState()
        {
            if (await UniTaskEx.DelayFrame(1, this))
            {
                return;
            }

            var info = _gameIapManager.GetSubscriptionInfo();
            if (info == null)
            {
                subscribePanel.SetActive(false);
                return;
            }

            _productUi.button.interactable = !info.isActive || !info.isCancelled; 
            subscribePanel.SetActive(true);
            unsubscribePanel.SetActive(info.isActive);
            Debug.Log($"UpdateState: info.isActive = {info.isActive} info.isCancelled = {info.isCancelled}");
            activePanel.SetActive(info.isActive && !info.isCancelled);
            if (info.isActive)
            {
                pricePanel.SetActive(false);
            }

            canceledPanel.SetActive(info.isCancelled);
            if (info.isCancelled)
            {
                var lastTime = info.expireDate - DateTime.Now;
                Debug.Log($"lastTime ={lastTime} info.expireDate = {info.expireDate} DateTime.Now = {DateTime.Now}");
                string date = $"{lastTime.Days}{ScriptLocalization.Labels.DayShort} {lastTime.Hours}{ScriptLocalization.Labels.HourShort}";
                canceledText.text = $"{ScriptLocalization.Labels.Active} {date}";
            }
        }
    }
}