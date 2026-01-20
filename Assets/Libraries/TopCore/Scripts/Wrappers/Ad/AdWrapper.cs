#define USE_BANNERS_
using System;
using UnityEngine;
// ReSharper disable AccessToStaticMemberViaDerivedType

namespace TopCore
{
#if UNITY_EDITOR
    using UnityEditor;
    using System.IO;

#endif

    /// <summary>
    ///     AdWrapper v1.5.1 | 18.01.2024
    ///     Враппер для YandexAds
    /// </summary>
    /// History
    /// v.1.5.1 [02.02.2024] - добавил дефейн LOCK_SCREEN_ON_AD и вынес isAdRemoved в AdWrapper вместо того чтобы не вызывать SaveBox из Ad классов
    [AddComponentMenu("TopCore/Ad Wrapper")]
    public class AdWrapper : MonoBehaviour
    {
        public delegate void WrapperDelegate();
        public static event WrapperDelegate EventReady;
        public static event Action EventInitialized;
        public static bool isInitialized;

        public delegate void WrapperPauseDelegate(bool aPaused);
        public event WrapperPauseDelegate EventPause;

        #region Public Variables

        [HideInInspector]
        public bool hideRewarded;

        [HideInInspector]
        public bool hideBanner;

        [HideInInspector]
        public bool hideInterstitial;

        [HideInInspector] 
        public bool isAdEnabled;

        #endregion Public Variables

        #region Private Variables

        private static bool _isReady;

        private static AdWrapper _instance;
#if USE_BANNERS
        private static AdBanner _banner;
#endif
        private static AdRewarded _rewarded;
        private static AdInterstitial _interstitial;
        
        private static AdSettings _settings;

        #endregion Private Variables

        #region Getters / Setters

        public static AdWrapper instance => _instance;

        public static string version => "1.5.1";

        /// <summary>
        ///     Референс на настройки рекламы.
        /// </summary>
        public static AdSettings settings
        {
            get
            {
                if (_settings == null)
                {
                    Setup();
                }

                ADebug.Assert(_settings == null, "Can't load AdSettings!", "[AdWrapper]");
                return _settings;
            }
        }

        /// <summary>
        ///     Определяет стоит ли использовать кастомную задержку между интерстишелами.
        /// </summary>
        public static bool isUseDelayBetweenInterstitials { get; set; }

        /// <summary>
        ///     Определяет задержку в секундах между интерстишелами.
        /// </summary>
        public static float delayBetweenInterstitials { get; set; }

        #if USE_BANNERS
        /// <summary>
        ///     Референс на экземпляр обертки для баннера.
        /// </summary>
        public static AdBanner banner
        {
            get
            {
                ADebug.Assert(_banner == null, "Banner not initialized!", "[AdWrapper]");
                return _banner;
            }
            private set => _banner = value;
        }
        #endif

        /// <summary>
        ///     Референс на экземпляр обертки для ревардед видео.
        /// </summary>
        public static AdRewarded rewarded
        {
            get
            {
                ADebug.Assert(_rewarded == null, "Rewarded not initialized!", "[AdWrapper]");
                return _rewarded;
            }
            private set => _rewarded = value;
        }

        /// <summary>
        ///     Референс на экземпляр обертки для интерстишел видео.
        /// </summary>
        public static AdInterstitial interstitial
        {
            get
            {
                ADebug.Assert(_interstitial == null, "Interstitial not initialized!", "[AdWrapper]");
                return _interstitial;
            }
            private set => _interstitial = value;
        }

        public static bool isAdRemoved => false;
        #endregion Getters / Setters

        #region Unity Calls

        private void Awake()
        {
            _instance = this;
            _isReady = true;

            isUseDelayBetweenInterstitials = settings.isUseDelayBetweenInterstitials;
            delayBetweenInterstitials = settings.delayBetweenInterstitials;

#if AD_WRAPPER

            //TODO: подписка на события SDK
            
#endif

            interstitial = new AdInterstitial(this);
            rewarded = new AdRewarded(this);
#if USE_BANNERS
            banner = new AdBanner(this);
            banner.Show();
#endif
#if AD_WRAPPER
            isAdEnabled = true;
#endif
            isInitialized = true;
            EventInitialized?.Invoke();
            EventReady?.Invoke();
            Debug.Log("AdWrapper: Initialized");
        }

        private void OnApplicationPause(bool aIsPaused)
        {
            EventPause?.Invoke(aIsPaused);
            ADebug.Verbose($"Application Pause: {aIsPaused}", "[AdWrapper]");
        }

        #endregion Unity Calls

        #region Public Methods


        public void Track(AdId aId)
        {
            if (_settings.trackStats)
            {
                StatsWrapper.Track(aId);
            }
        }

        public void Track(AdId aId, string aKey, string aValue)
        {
            if (_settings.trackStats)
            {
                StatsWrapper.Track(aId, new[]
                {
                    (name: aKey, value: aValue)
                });
            }
        }

        public void Track(AdId aId, int aCode, string aPlaceName)
        {
            if (_settings.trackStats)
            {
                StatsWrapper.Track(aId, new[]
                {
                    (name: "code", value: aCode.ToString()),
                    (name: "place", value: aPlaceName)
                });
            }
        }

        public void Track<T>(T aId, (string name, string value)[] aProperties) where T : Enum
        {
            if (_settings.trackStats)
            {
                StatsWrapper.Track(aId, aProperties);
            }
        }

        public static bool IsReady()
        {
            return _isReady;
        }

        public bool IsAdRemoved()
        {
            return isAdRemoved;
        }

        #endregion Public Methods

        #region Private Methods

        private static void Setup()
        {
            try
            {
                _settings = (AdSettings)Resources.Load("TopCore/AdSettings", typeof(AdSettings));
#if UNITY_EDITOR
                if (_settings == null)
                {
                    //If the settings asset doesn't exist, then create it. We require a resources folder
                    if (!Directory.Exists(Application.dataPath + "/Resources"))
                    {
                        Directory.CreateDirectory(Application.dataPath + "/Resources");
                    }

                    if (!Directory.Exists(Application.dataPath + "/Resources/GameCore"))
                    {
                        Directory.CreateDirectory(Application.dataPath + "/Resources/TopCore");
                        ADebug.Warning("`Resources/TopCore` folder is required to store settings. It was created!", "[AdWrapper]");
                    }

                    const string path = "Assets/Resources/TopCore/AdSettings.asset";

                    if (File.Exists(path))
                    {
                        AssetDatabase.DeleteAsset(path);
                        AssetDatabase.Refresh();
                    }

                    var asset = ScriptableObject.CreateInstance<AdSettings>();
                    AssetDatabase.CreateAsset(asset, path);
                    AssetDatabase.Refresh();

                    AssetDatabase.SaveAssets();
                    ADebug.Warning("Settings file didn't exist and was created.", "[AdWrapper]");
                    Selection.activeObject = asset;

                    _settings = asset;
                }
#endif
            }
            catch (Exception aException)
            {
                ADebug.Error($"Error getting Settings: {aException}", "[AdWrapper]");
            }
        }

        #endregion Private Methods
    }
}