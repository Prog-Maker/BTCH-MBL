using System;
using System.Linq;
using I2.Loc;
using TMPro;
using TopCore;
using TopCore.Store;
using TopCore.UI;
using UnityEngine;

namespace StoreOffer
{
    public class StoreProductTimerUi : MonoBehaviour
    {
        public event Action EventStart;
        public event Action EventComplete;


        public TMP_Text timerText;
        public string timerFormat = "<size=175%><sprite=2></size>{0}:{1}";

        public LocalizedString timerPrefixTerm;
        public LocalizedString fakeTimerPrefixTerm;
        public LocalizedString hoursTerm;
        public LocalizedString minutesTerm;
        public LocalizedString secondsTerm;


        public bool isInitialized {get; private set; }

        private string _timerName;
        private string _timerPrefix;
        private Action _onTimerCompleteHandler;

        #region Public Methods

        public void UpdateTimerState(StoreProductInfo productInfo)
        {
            if (isInitialized)
            {
                return;
            }
            _timerName = string.Format(StoreProductData.TIMER_NAME, productInfo.storeProductId);
            //Debug.Log($"UpdateTimerState: _timerName = {_timerName}");
            string term = productInfo.properties.Any(p => p.Key == PropertyNameEnum.Timer) ? timerPrefixTerm : fakeTimerPrefixTerm;
            _timerPrefix = LocWrapper.GetTranslation(term);

            // Debug.Log($"UpdateTimerState: _timerName = {_timerName} term= {term} _timerPrefix = {_timerPrefix}");

            SaveableTimer.OnStart += TimerStart;
            SaveableTimer.OnUpdate += TimerUpdate;
            SaveableTimer.OnComplete += TimerComplete;

            isInitialized = true;
        }

        public bool IsTimerActive()
        {
            return SaveableTimer.IsTimerActive(_timerName);
        }

        #endregion Public Methods

        #region Private Methods

        private void TimerStart(string timerName)
        {
            if (timerName != _timerName)
            {
                return;
            }

            EventStart?.Invoke();
        }

        private void TimerComplete(string timerName)
        {
            if (timerName != _timerName)
            {
                return;
            }
            timerText.text = string.Empty;
            EventComplete?.Invoke();
            _onTimerCompleteHandler?.Invoke();
            _onTimerCompleteHandler = null;
        }

        private void TimerUpdate(string timerName, float value)
        {
            if (timerName != _timerName)
            {
                return;
            }

            var timer = TimeSpan.FromSeconds(value);
            string text = timer.Hours > 0
                              ? string.Format(timerFormat, _timerPrefix, $"{timer.Hours:D2}{hoursTerm}", $"{timer.Minutes:D2}{minutesTerm}")
                              : string.Format(timerFormat, _timerPrefix, $"{timer.Minutes:D2}{minutesTerm}", $"{timer.Seconds:D2}{secondsTerm}");

            timerText.text = text;
        }

        #endregion Private Methods

        public void SetOnTimerComplete(Action callback)
        {
            _onTimerCompleteHandler = callback;
        }
    }
}