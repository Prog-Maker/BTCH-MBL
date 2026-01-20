#define LOCK_SCREEN_ON_AD_

using System;
using System.Collections;
using Anthill.Inject;
using TopCore.Adapters;
using UnityEngine;

// ReSharper disable AccessToStaticMemberViaDerivedType

namespace TopCore
{
#if GAMEANALYTICS
    using GameAnalyticsSDK;
#endif

    public class AdRewarded
    {
        #region Public Variables

        public delegate void RewardedDelegate();

#if AD_WRAPPER
        /// <summary>
        ///     Вызывается когда видео загружено и готово к показу.
        /// </summary>
        public event RewardedDelegate EventReady;

        /// <summary>
        ///     Вызывается когда видео открылось и началось воспроизведение.
        /// </summary>
        public event RewardedDelegate EventOpened;

        /// <summary>
        ///     Вызывается когда видео было закрыто при любом раскладе:
        ///     получена награда, не получина награда, ошибка воспроизведения.
        /// </summary>
        public event RewardedDelegate EventClosed;

        /// <summary>
        ///     Вызывается перед закрытием видео если игрок получил награду.
        /// </summary>
        public event RewardedDelegate EventSuccess;

        /// <summary>
        ///     Вызывается перед закрытием видео если игрок не получил награду.
        /// </summary>
        public event RewardedDelegate EventFailure;

        /// <summary>
        ///     Вызывается при взаимодействии с рекламой.
        /// </summary>
        public event RewardedDelegate EventClick;
#endif

        #endregion Public Variables

        #region Private Variables
            
        private readonly AdWrapper _wrapper;
        private string _placeName;
        private int _retryAttempt;

        private bool _needTrack;
        private const string SelfName = "[AdRewarded]";
        private GameObject _container;
        private AdRewardedAdapter _rewarded;

#if LOCK_SCREEN_ON_AD
        private readonly RhythmGame.AdLockerController _adLockerController;
#endif
        
        #endregion Private Variables

        #region Getters / Setters

        public bool IsGotReward { get; private set; }

        public bool IsReady
        {
            get
            {
#if AD_WRAPPER
                if (_wrapper != null && !_wrapper.hideRewarded)
                {
                    return _rewarded.IsReady;
                }
#endif
                return false;
            }
        }

        #endregion Getters / Setters

        #region Public Methods

        public AdRewarded(AdWrapper aWrapper)
        {
            AntInject.Inject(this);

            _wrapper = aWrapper;
            ADebug.Verbose("Initialized.", SelfName);
#if AD_WRAPPER
#if LOCK_SCREEN_ON_AD
            _adLockerController = Menu.Get<RhythmGame.AdLockerController>();
#endif
            CreateAdAdapter();
#endif
            
            Request(true);
        }

        /// <summary>
        ///     Запрашивает загрузку нового видео.
        /// </summary>
        /// <param name="aForce">Если TRUE то принудительно запрашивает новое видео.</param>
        public void Request(bool aForce = false)
        {
            ADebug.Verbose($"Request, isForce: {aForce}", SelfName);
            Debug.Log($"Request, isForce: {aForce} AdWrapper.IsReady()  = {AdWrapper.IsReady() } _wrapper.hideRewarded = {_wrapper.hideRewarded}");
#if AD_WRAPPER
            if (AdWrapper.IsReady() && !_wrapper.hideRewarded && (aForce || !IsReady))
            {
                ADebug.Verbose("Request, MaxSdk.LoadRewardedAd", SelfName);
                //_rewardedAd.LoadAd(CreateAdRequest());
                Debug.Log($"Request: _rewardedAd.LoadAd");
            }
#endif
        }

        /// <summary>
        ///     Запускает процесс отображения и воспроизведения видео.
        /// </summary>
        /// <param name="aPlace">Имя места отображения видео.</param>
        /// <typeparam name="T">Enum</typeparam>
        /// <returns>AdRewarded</returns>
        public AdRewarded Show<T>(T aPlace) where T : Enum
        {
            _needTrack = true;
            return Show(aPlace.ToString());
        }

        /// <summary>
        ///     Запускает процесс отображения и воспроизведения видео.
        /// </summary>
        /// <param name="aPlaceName">Имя места отображения видео.</param>
        /// <returns>AdRewarded</returns>
        public AdRewarded Show(string aPlaceName)
        {
            _needTrack = true;
            IsGotReward = false;
            _placeName = aPlaceName;
            ADebug.Verbose($"Show on `{_placeName}`.", SelfName);
#if AD_WRAPPER
            if (AdWrapper.IsReady() && !_wrapper.hideRewarded)
            {
                if (IsReady)
                {
                    Track(AdTrackId.video_ads_started, "start");
                    _rewarded.Show(_placeName);
                    
                    // _adLockerController.SetTopText(string.Empty).SetBottomText(I2.Loc.ScriptLocalization.Labels.AdDescription).OnShowComplete(
                    //     () =>
                    //     {
                    //         
                    //     }).Show();
                }
                else
                {
                    ADebug.Verbose("Video not ready yet.", SelfName);
                }
            }
#endif
            return this;
        }

        /// <summary>
        ///     Запускает процесс отображения и воспроизведения видео.
        /// </summary>
        /// <returns>AdRewarded</returns>
        public AdRewarded Show()
        {
            _needTrack = true;
            IsGotReward = false;
            _placeName = "Unnamed";
            ADebug.Verbose($"Show on `{_placeName}`.", SelfName);
#if AD_WRAPPER
            if (AdWrapper.IsReady() && !_wrapper.hideRewarded)
            {
                if (IsReady)
                {
                    _rewarded.Show(_placeName);
                }
                else
                {
                    ADebug.Verbose("Video not ready yet.", SelfName);
                }
            }
#endif
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на готовность видео к показу.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdRewarded</returns>
        public AdRewarded OnReady(RewardedDelegate aCallback)
        {
            if (_rewarded == null)
            {
                return this;
            }
            _rewarded.OnReady(aCallback);
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие открытия видео.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdRewarded</returns>
        public AdRewarded OnOpened(RewardedDelegate aCallback)
        {
            if (_rewarded == null)
            {
                return this;
            }
            _rewarded.OnOpen(aCallback);
            return this;
        }

        /// <summary>
        ///     Устаналивает одноразовый вызов на событие закрытия видео.
        ///     Вызывается при любом раскладе: если награда получена, если награда
        ///     не получена (видео закрыто пользователем), если возникла ошибка
        ///     воспроизведения.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdRewarded</returns>
        public AdRewarded OnClosed(RewardedDelegate aCallback)
        {
            if (_rewarded == null)
            {
                return this;
            }
            _rewarded.OnClosed(aCallback);
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие успешного получения награды.
        ///     Вызывается до закрытия видео.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdRewarded</returns>
        public AdRewarded OnSuccess(RewardedDelegate aCallback)
        {
            if (_rewarded == null)
            {
                return this;
            }
            _rewarded.OnSucces(aCallback);
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие не получения награды:
        ///     видео было закрыто пользователем, или не удалось воспроизвести.
        ///     Вызывается до закрытия видео.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdRewarded</returns>
        public AdRewarded OnFailure(RewardedDelegate aCallback)
        {
            if (_rewarded == null)
            {
                return this;
            }
            _rewarded.OnFailure(aCallback);
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие взаимодействия с рекламой.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdRewarded</returns>
        public AdRewarded OnClick(RewardedDelegate aCallback)
        {
            if (_rewarded == null)
            {
                return this;
            }
            _rewarded.OnClick(aCallback);
            return this;
        }

        /// <summary>
        ///     Очищает все одноразовые обратные вызовы.
        /// </summary>
        /// <returns>AdRewarded</returns>
        public AdRewarded ClearCallbacks()
        {
            _rewarded.ClearCallbacks();
            return this;
        }

        #endregion Public Methods

        #region Private Methods
#if AD_WRAPPER
        private void CreateAdAdapter() 
        {
            _rewarded = new MaxSdkRewardedAdapter();

            _rewarded.EventReady += ReadyHandler;
            _rewarded.EventOpened += DisplayedHandler;
            _rewarded.EventClosed += ClosedHandler;
            _rewarded.EventSuccess += SuccessHandler; 
            
            _rewarded.Initialize(_wrapper);
        }
#endif            
        private IEnumerator WaitReload()
        {
            _retryAttempt++;
            double retryDelay = Math.Pow(2, Math.Min(6, _retryAttempt));
            yield return new WaitForSeconds((float)retryDelay);
            ADebug.Verbose($"Wait for reload. Attempt: {_retryAttempt}", SelfName);
            Request();
        }

        #endregion Private Methods

        #region Event Handlers

#if AD_WRAPPER
        private void ReadyHandler()
        {
            _retryAttempt = 0;

            EventReady?.Invoke();

            ADebug.Verbose("Video is ready.", SelfName);
        }

        private void LoadFailedHandler()
        {
            _wrapper.StartCoroutine(WaitReload());
        }
        
        private void DisplayedHandler()
        {
            EventOpened?.Invoke();

            _wrapper.Track(AdId.AdRewardShow, "place", _placeName);
            Track(AdTrackId.video_ads_started, "start");
            
            _needTrack = true;

#if GAMEANALYTICS
            GameAnalytics.StartTimer(_placeName);
            _wrapper.EventPause += AppPauseHandler;
#endif
            ADebug.Verbose($"Rewarded video is Started", SelfName);
        }
        
        private void AdClickedHandler(object sender, EventArgs e)
        {
            EventClick?.Invoke();

#if GAMEANALYTICS
            //GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.RewardedVideo, "YandexAds", _placeName);
#endif
            ADebug.Verbose($"Rewarded video is Clicked.", SelfName);
        }

        private void SuccessHandler()
        {
            ADebug.Verbose($"Rewarded video is Success.", SelfName);
           
            IsGotReward = true;
            
            EventSuccess?.Invoke();

#if GAMEANALYTICS
                GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.RewardedVideo, "YandexAds", _placeName);
#endif
        }
        
        private void ClosedHandler()
        {
            AdWrapper.interstitial.UpdateCooldown();
            EventClosed?.Invoke();
#if GAMEANALYTICS
            _wrapper.EventPause -= AppPauseHandler;
            GameAnalytics.StopTimer(_placeName);
            long elapsedTime = GameAnalytics.StopTimer(_placeName);
            GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.RewardedVideo, "YandexAds", _placeName, elapsedTime);
#endif
            ADebug.Verbose("Closed.", SelfName);

            // Запрос следующего видео.
            Request(true);
        }

        private void AppPauseHandler(bool aPaused)
        {
#if GAMEANALYTICS
            if (aPaused)
            {
                GameAnalytics.PauseTimer(_placeName);
            }
            else
            {
                GameAnalytics.ResumeTimer(_placeName);
            }
#endif
        }

#endif

        #endregion Event Handlers

        #region Statictics

        private void Track(AdTrackId aId, string result)
        {
            if (!_needTrack)
            {
                return;
            }

            //Debug.Log($"AdWrapper Track: aId = {aId} result = {result} _placeName = {_placeName}");
            _wrapper.Track(aId,
                           new[]
                           {
                               ("ad_type", "rewarded"),
                               ("placement", _placeName),
                               ("result", result),
                               ("connection", Application.internetReachability == NetworkReachability.NotReachable ? "0" : "1")
                           });
            _needTrack = false;
        }


        #endregion Statictics
#if AD_WRAPPER
        // private void HideAdLocker()
        // {
        //     _adLockerController.Hide();
        // }
        //
        // private AdRequest CreateAdRequest()
        // {
        //     return new AdRequest.Builder().Build();
        // }
#endif
    }
}