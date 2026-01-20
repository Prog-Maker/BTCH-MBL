#define LOCK_SCREEN_ON_AD_

using System;
using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Anthill.Inject;
using TopCore.Adapters;
using UnityEngine;

namespace TopCore
{
#if GAMEANALYTICS
    using GameAnalyticsSDK;

#endif

    [SuppressMessage("ReSharper", "AccessToStaticMemberViaDerivedType")]
    public class AdInterstitial
    {
        #region Public Variables

        public delegate void InterstitialDelegate();

#if AD_WRAPPER
        /// <summary>
        ///     Вызывается когда видео загружено и готово к показу.
        /// </summary>
        public event InterstitialDelegate EventReady;

        /// <summary>
        ///     Вызывается когда видео загружено и началл проигрываться.
        /// </summary>
        public event InterstitialDelegate EventOpened;

        /// <summary>
        ///     Вызывается когда видео закрылось при любом раскладе:
        ///     пользователь закрыл видео, возникла ошибка воспроизведение или закрылось
        ///     автоматически.
        /// </summary>
        public event InterstitialDelegate EventClosed;
#endif

        #endregion Public Variables

        #region Private Variables

        private int _retryAttempt;
        private readonly AdWrapper _wrapper;
        private string _placeName;

        private bool _needTrack;
        private const string SelfName = "[AdInterstitial]";

#if AD_WRAPPER
#if LOCK_SCREEN_ON_AD
        private readonly AdLockerController _adLockerController;
#endif
        private TinySauceInterstitial _interstitial;
        private GameObject _container;
#endif

        #endregion Private Variables

        #region Getters / Setters

        public float LastInterstitialTime { get; private set; } = -1.0f;

        public bool IsReady
        {
            get
            {
                bool result = false;
#if AD_WRAPPER
                if (_wrapper != null && !_wrapper.hideInterstitial && _interstitial.IsReady)
                {
                    float time = Time.realtimeSinceStartup - LastInterstitialTime;
                    if (AdWrapper.isUseDelayBetweenInterstitials &&
                        (time > AdWrapper.delayBetweenInterstitials ||
                         LastInterstitialTime < 0.0f))
                    {
                        result = true;
                    }
                    else if (!AdWrapper.isUseDelayBetweenInterstitials)
                    {
                        result = true;
                    }
                    else
                    {
                        ADebug.Verbose($"Inter is not available yet. Time since last showing {time.ToString("0.00")} sec.", SelfName);
                    }
                }
#endif
                return result;
            }
        }

        public bool IsCooldown
        {
            get
            {
                bool result = true;
#if AD_WRAPPER
                float time = Time.realtimeSinceStartup - LastInterstitialTime;
                if (AdWrapper.isUseDelayBetweenInterstitials &&
                    (time > AdWrapper.delayBetweenInterstitials ||
                     LastInterstitialTime < 0.0f))
                {
                    result = false;
                }
                else if (!AdWrapper.isUseDelayBetweenInterstitials)
                {
                    result = false;
                }
                else
                {
                    ADebug.Verbose($"Inter is not available yet. Time since last showing {time.ToString("0.00")} sec.", SelfName);
                }

#endif
                return result;
            }
        }

        public float CooldownRemain
        {
            get
            {
                float result = -1;
#if AD_WRAPPER
                if (AdWrapper.isUseDelayBetweenInterstitials)
                {
                    result = AdWrapper.delayBetweenInterstitials - (Time.realtimeSinceStartup - LastInterstitialTime);
                }
#endif
                return result;
            }
        }

        #endregion Getters / Setters

        #region Public Methods

        public AdInterstitial(AdWrapper aWrapper)
        {
            AntInject.Inject(this);

            _wrapper = aWrapper;
            ADebug.Verbose("Initialized.", SelfName);
#if AD_WRAPPER
#if LOCK_SCREEN_ON_AD
            _adLockerController = Menu.Get<AdLockerController>();
#endif
            //MobileAds.SetAgeRestrictedUser(true);
            // _container = new GameObject("Interstitial");
            // GameObject.DontDestroyOnLoad(_container);

            _interstitial = new TinySauceInterstitial();

            _interstitial.EventReady += ReadyHandler;
            _interstitial.EventClosed += ClosedHandler;
            _interstitial.EventOpened += DisplayedHandler;

            _interstitial.Initialize(_wrapper);
            _interstitial.LoadAd();

#endif
            Request(true);
        }

        /// <summary>
        ///     Запрашивает загрузку нового видео.
        /// </summary>
        /// <param name="aForce">Если TRUE то принудительно запрашивает новое видео.</param>
        public void Request(bool aForce = false)
        {
#if AD_WRAPPER
            if (AdWrapper.IsReady() && (aForce || !IsReady))
            {
                _interstitial.LoadAd();
            }
#endif
        }

        /// <summary>
        ///     Запускает воспроизведение видео.
        /// </summary>
        /// <param name="aPlace">Место отображения видео.</param>
        /// <typeparam name="T">Enum</typeparam>
        /// <returns>AdInterstitial</returns>
        public AdInterstitial Show<T>(T aPlace) where T : Enum
        {
            return Show(aPlace.ToString());
        }

        public AdInterstitial Show(string aPlaceName)
        {
            if (_wrapper.IsAdRemoved())
            {
                return this;
            }

            StatsWrapper.Track(AdTrackId.video_ads_available,
                               new[]
                               {
                                   ("ad_type", "interstitial"),
                                   ("placement", aPlaceName),
                                   ("result", AdWrapper.interstitial.IsReady ? "success" : "not_available"),
                                   ("connection", Application.internetReachability == NetworkReachability.NotReachable ? "0" : "1")
                               });

            _needTrack = true;
            _placeName = aPlaceName;
            ADebug.Verbose($"Show on `{_placeName}` place.", SelfName);
#if AD_WRAPPER
            if (AdWrapper.IsReady())
            {
                if (IsReady)
                {
                    _interstitial.Show(_placeName);
                    //Track(AdTrackId.video_ads_started, "start");
                    
                    // _adLockerController.SetTopText(ScriptLocalization.Labels.AdPause).SetBottomText(ScriptLocalization.Labels.AdDescription).OnShowComplete(
                    //     () =>
                    //     {
                    //         
                    //         
                    //     }).Show();
                }
                else
                {
                    ADebug.Verbose("Video not available yet.", SelfName);
                }
            }
#endif
            return this;
        }

        /// <summary>
        ///     Запускает воспроизведение видео.
        /// </summary>
        /// <returns>AdInterstitial</returns>
        public AdInterstitial Show()
        {
            if (_wrapper.IsAdRemoved())
            {
                return this;
            }

            _needTrack = true;
            _placeName = "Unnamed";
            ADebug.Verbose($"Show on `{_placeName}` place.", SelfName);
#if AD_WRAPPER
            if (AdWrapper.IsReady())
            {
                if (IsReady)
                {
                    _interstitial.Show(_placeName);
                }
                else
                {
                    ADebug.Verbose("Video not available yet.", SelfName);
                }
            }
#endif
            return this;
        }
        
        public void UpdateCooldown()
        {
            LastInterstitialTime = Time.realtimeSinceStartup;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие загрузки и готовности к показу видео.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdInterstitial</returns>
        
#if AD_WRAPPER
        public AdInterstitial OnReady(InterstitialDelegate aCallback)
        {
            _interstitial.OnReady(aCallback);
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие когда видео открылось.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdInterstitial</returns>
        public AdInterstitial OnOpened(InterstitialDelegate aCallback)
        {
            _interstitial.OnOpened(aCallback);
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый вызов на событие закрытия видео при любом раскладе:
        ///     награда получена, награда не получена, ролик не удалось отобразить,
        ///     видео было закрыто пользователем.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        /// <returns>AdInterstitial</returns>
        public AdInterstitial OnClosed(InterstitialDelegate aCallback)
        {
            _interstitial.OnClosed(aCallback);
            return this;
        }

        public AdInterstitial ClearCallbacks()
        {
            _interstitial.ClearCallbacks();
            return this;
        }
#endif
        #endregion Public Methods

        #region Private Methods

        private IEnumerator WaitReload()
        {
            // We recommend retrying with exponentially higher delays up to a
            // maximum delay (in this case 64 seconds)
            _retryAttempt++;
            double retryDelay = Math.Pow(2, Math.Min(6, _retryAttempt));
            yield return new WaitForSeconds((float)retryDelay);
            Request();
        }

    #endregion Private Methods

        #region Event Handlers

#if AD_WRAPPER
            private void DisplayedHandler()
            {
                EventOpened?.Invoke();
            }

            private void ClosedHandler()
            {
                UpdateCooldown();
                EventClosed?.Invoke();
            }

            private void ReadyHandler()
            {
                EventReady?.Invoke();
            }
#endif
            
#if AD_WRAPPER
        private void LoadedHandler()
        {
            EventReady?.Invoke();

            ADebug.Verbose("Interstitial Video is Ready.", SelfName);
            _retryAttempt = 0;
        }

        private void FailedToDisplayHandler()
        {
#if GAMEANALYTICS
            GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.Interstitial, "YandexAd", _placeName);
#endif
            ADebug.Verbose($"Interstitial Video show Failed.", SelfName);

            ClosedHandler();
            Request();
        }

        private void ClickedHandler(object sender, EventArgs e)
        {
            Track(AdTrackId.video_ads_watch, "clicked");

#if GAMEANALYTICS
            GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.Interstitial, "YandexAds", _placeName);
#endif
            ADebug.Verbose("Interstitial Video is clicked.", SelfName);
        }

        private void InterstitialShownHandler()
        {
            EventOpened?.Invoke();

            _needTrack = true;

#if GAMEANALYTICS
            GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.Interstitial, "YandexAds", _placeName);
#endif
            ADebug.Verbose("Interstitial Video is Showed.", SelfName);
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
                               ("ad_type", "interstitial"),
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