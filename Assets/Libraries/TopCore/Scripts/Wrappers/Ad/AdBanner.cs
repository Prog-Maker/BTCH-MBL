#if USE_BANNERS
#if AD_WRAPPER
using YandexMobileAds;
using YandexMobileAds.Base;
#endif

namespace TopCore
{
	using UnityEngine;
	using System.Collections;
	using System;

	public class AdBanner
	{
	#region Public Variables

#if AD_WRAPPER
		public event Action EventExpanded;
		public event Action EventCollapsed;
		public event Action EventLoaded;

		public delegate void BannerLoadFailedDelegate(string aDescription, int aCode);
		public event BannerLoadFailedDelegate EventLoadFailed;
#endif

	#endregion

	#region Private Variables

		private AdWrapper _wrapper = null;

		private bool _isBackgroundExists = false;
		private int _retryAttempt;

		private const string SelfName = "[AdBanner]";
#if AD_WRAPPER
        private Banner _banner;
#endif
	#endregion

	#region Getters / Setters

		public bool IsBackground => _isBackgroundExists;

	#endregion

	#region Public Methods

		public AdBanner(AdWrapper aWrapper)
		{
			_wrapper = aWrapper;
			ADebug.Verbose("Initialized.", SelfName);

#if AD_WRAPPER
            AdSize bannerMaxSize = AdSize.FlexibleSize(GetScreenWidthDp(), 100);
            // Or set sticky banner maximum width
            //AdSize bannerMaxSize = AdSize.StickySize(GetScreenWidthDp());
            _banner = new Banner(_wrapper.BannerKey, bannerMaxSize, AdPosition.BottomCenter);

            _banner.OnAdLoaded += AdLoadedHandler;
            _banner.OnAdFailedToLoad += AdFailedToLoadHandler;
            _banner.OnReturnedToApplication += ReturnedToApplicationHandler;
            _banner.OnLeftApplication += LeftApplicationHandler;
            _banner.OnAdClicked += AdClickedHandler;
            _banner.OnImpression += ImpressionHandler;
#endif

			Request();
		}



        public AdBanner Show()
		{
            if (!_wrapper.hideRewarded)
            {
				ADebug.Verbose("Show.", SelfName);
#if AD_WRAPPER
                _banner.Show();
#endif
			}
			
			return this;
		}

		public AdBanner Hide()
		{
			ADebug.Verbose("Hide.", SelfName);
#if AD_WRAPPER
            _banner.Hide();
#endif
			_isBackgroundExists = false;
			return this;
		}

		public AdBanner Request()
		{
			if (!_wrapper.hideRewarded)
			{
#if AD_WRAPPER
                _banner.LoadAd(this.CreateAdRequest());
#endif
			}
			return this;
		}

		public AdBanner Destroy()
		{
#if AD_WRAPPER
            _banner.Destroy();
#endif
			return this;
		}

	#endregion

	#region Event Handlers

#if AD_WRAPPER
        private void AdLoadedHandler(object sender, EventArgs e)
        {
            _retryAttempt = 0;
            ADebug.Verbose($"Loaded. ({e})", SelfName);

            // Set background or background color for banners to be fully functional
            if (_isBackgroundExists == false)
            {
                _banner.Show();
                _isBackgroundExists = true;
            }

            EventLoaded?.Invoke();
        }

        private void AdFailedToLoadHandler(object sender, AdFailureEventArgs e)
        {
            _wrapper.Track(AdId.AdBannerError, e.Message, "main");
            ADebug.Verbose($"Load Failed. Description: {e.Message}", SelfName);
            EventLoadFailed?.Invoke(e.Message, -1);
            _wrapper.StartCoroutine(WaitReload());
        }

        private void ReturnedToApplicationHandler(object sender, EventArgs e)
        {
            ADebug.Verbose($"Banner ReturnedToApplication. ", SelfName);
            EventCollapsed?.Invoke();
        }

        private void LeftApplicationHandler(object sender, EventArgs e)
        {
            ADebug.Verbose($"Banner LeftApplication. ", SelfName);
        }

        private void AdClickedHandler(object sender, EventArgs e)
        {
            ADebug.Verbose($"Banner  AdClicked. ", SelfName);
        }

        private void ImpressionHandler(object sender, ImpressionData e)
        {
            ADebug.Verbose($"Banner Impression. ", SelfName);
        }
#endif

	#endregion

	#region Private Methods
#if AD_WRAPPER
		private IEnumerator WaitReload()
		{
			_retryAttempt++;
			double retryDelay = Math.Pow(2, Math.Min(6, _retryAttempt));
			yield return new WaitForSeconds(_retryAttempt);
			Request();
		}

        private int GetScreenWidthDp()
        {
            int screenWidth = (int)Screen.safeArea.width;
            return ScreenUtils.ConvertPixelsToDp(screenWidth);
        }

        private AdRequest CreateAdRequest()
        {
            return new AdRequest.Builder().Build();
        }
#endif
	#endregion
	}
}
#endif