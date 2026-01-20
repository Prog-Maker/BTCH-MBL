using System;
using System.Collections;
using UnityEngine;

namespace TopCore.Adapters
{
    public class MaxSdkRewardedAdapter : AdRewardedAdapter
    {
        #region Events
        public override event AdRewarded.RewardedDelegate EventReady;
        public override event AdRewarded.RewardedDelegate EventOpened;
        public override event AdRewarded.RewardedDelegate EventClosed;
        public override event AdRewarded.RewardedDelegate EventSuccess;
        public override event AdRewarded.RewardedDelegate EventFailure;
        public override event AdRewarded.RewardedDelegate EventClicked; 
        #endregion

        #region Private Variables
        private bool _isRewardedSuccess;

#if AppLovin
        private MaxSdkBase.Reward _rewardData;
#endif

        private AdWrapper _wrapper;
        private string _placeName;
        private int _retryAttempt; 
        #endregion

        #region Getters
        public override bool IsSuccess => _isRewardedSuccess;
#if AppLovin
        public override bool IsReady => MaxSdk.IsRewardedAdReady(GetUnitIdentifier());
#else
        public override bool IsReady => false;
#endif

        #endregion

        #region AdRewardedAdapter
        public override void LoadAd()
        {
#if AppLovin
            MaxSdk.LoadRewardedAd(GetUnitIdentifier());
#endif
        }

        public override void Show(string placeName)
        {
            _isRewardedSuccess = false;
            _placeName = placeName;

            if (AdWrapper.IsReady())
            {
                if (IsReady)
                {
#if AppLovin
                    MaxSdk.ShowRewardedAd(GetUnitIdentifier(), _placeName);
#endif
                }
            }
        }

        public override void Initialize(AdWrapper aWrapper)
        {
            _wrapper = aWrapper;
#if AppLovin
            MaxSdkCallbacks.Rewarded.OnAdLoadedEvent += LoadedHandler;
            MaxSdkCallbacks.Rewarded.OnAdLoadFailedEvent += LoadFailedHandler;
            MaxSdkCallbacks.Rewarded.OnAdHiddenEvent += HiddenHandler;
            MaxSdkCallbacks.Rewarded.OnAdDisplayedEvent += DisplayedHandler;
            MaxSdkCallbacks.Rewarded.OnAdReceivedRewardEvent += RecievedRewardHandler;
            MaxSdkCallbacks.Rewarded.OnAdDisplayFailedEvent += FailedToDisplayHandler;
            MaxSdkCallbacks.Rewarded.OnAdClickedEvent += ClickedHandler;

            // AppLovin SDK is initialized, start loading ads
            MaxSdk.InitializeSdk();
            MaxSdk.SetVerboseLogging(false);
            MaxSdk.SetHasUserConsent(true);
            MaxSdk.SetIsAgeRestrictedUser(false);
            MaxSdk.SetMuted(true);
            Debug.Log("MaxSdkRewardedAdapter: MaxSdk.InitializeSdk()");
            Request(true);
#endif
        } 
        #endregion

        #region Public Methods
        /// <summary>
        ///     Запрашивает загрузку нового видео.
        /// </summary>
        /// <param name="aForce">Если TRUE то принудительно запрашивает новое видео.</param>
        public void Request(bool aForce = false)
        {
            ADebug.Verbose($"Request, isForce: {aForce} AdWrapper.IsReady() = {AdWrapper.IsReady()}");
#if AD_WRAPPER
            if (AdWrapper.IsReady() && !_wrapper.hideRewarded && (aForce || !IsReady))
            {
                ADebug.Verbose("Request, MaxSdk.LoadRewardedAd");
                MaxSdk.LoadRewardedAd(GetUnitIdentifier());
            }
#endif
        }
        #endregion

        #region Event Handlers
        #if AppLovin

        private void ClickedHandler(string arg1, MaxSdkBase.AdInfo info)
        {
            EventClicked?.Invoke();
            _onClicked?.Invoke();
        }

        private void FailedToDisplayHandler(string arg1, MaxSdkBase.ErrorInfo info1, MaxSdkBase.AdInfo info2) { }

        private void RecievedRewardHandler(string arg1, MaxSdkBase.Reward reward, MaxSdkBase.AdInfo info)
        {
            _isRewardedSuccess = true;
            _rewardData = reward;
        }

        private void DisplayedHandler(string arg1, MaxSdkBase.AdInfo info)
        {
            EventOpened?.Invoke();
            _onOpened?.Invoke();
        }

        private void HiddenHandler(string arg1, MaxSdkBase.AdInfo info)
        {
            if (_isRewardedSuccess)
            {
                EventSuccess?.Invoke();
                _onSuccess?.Invoke();
            }
            else
            {
                EventFailure?.Invoke();
                _onFailure?.Invoke();
            }

            EventClosed?.Invoke();
            _onClosed.Invoke();
            // Запрос следующего видео.
            Request(true);
        }

        private void LoadFailedHandler(string arg1, MaxSdkBase.ErrorInfo info)
        {
            Debug.Log($"MaxSdkRewardedAdapter: LoadFailedHandler arg1 = {arg1}");
            EventFailure?.Invoke();
            _wrapper.StartCoroutine(WaitReload());
        }

        private void LoadedHandler(string arg1, MaxSdkBase.AdInfo info)
        {
            Debug.Log($"MaxSdkRewardedAdapter: LoadedHandler arg1 = {arg1}");
            EventReady?.Invoke();
            _onReady.ForEach(x => x.Invoke());
        }

        #endif
        #endregion Event Handlers

        #region Private Methods
        private string GetUnitIdentifier()
        {
#if UNITY_ANDROID
            return AdWrapper.settings.android.rewarded;
#endif

#if UNITY_IOS
            return AdWrapper.settings.ios.rewarded;
#endif
            return string.Empty;
        }

        private IEnumerator WaitReload()
        {
            _retryAttempt++;
            double retryDelay = Math.Pow(2, Math.Min(6, _retryAttempt));
            yield return new WaitForSeconds((float)retryDelay);
            ADebug.Verbose($"Wait for reload. Attempt: {_retryAttempt} retryDelay = {retryDelay}");
            Request();
        }

        #endregion Private Methods
    }
}