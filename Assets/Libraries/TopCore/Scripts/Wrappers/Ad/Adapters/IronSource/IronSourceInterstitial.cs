#if IRON_SOURCE
using System.Collections;
using TopCore.UI;
using UnityEngine;
using static DatsGames.AdInterstitial;

namespace DatsGames
{
	public class IronSourceInterstitial : MonoBehaviour
	{
		public event InterstitialDelegate EventReady;
		public event InterstitialDelegate EventOpened;
		public event InterstitialDelegate EventClosed;
		public event InterstitialDelegate EventClicked;
		

#if UNITY_EDITOR
		public bool IsReady {get; private set;}
#else
		public bool IsReady => IronSource.Agent.isInterstitialReady();
#endif
		private InterstitialDelegate _onReady;
		private InterstitialDelegate _onOpened;
		private InterstitialDelegate _onClosed;
		private InterstitialDelegate _onClicked;
		private InterstitialDelegate _onShowFailed;

		private int _tryCount = 5;
		private bool _isLoading;
		private string _placeName;
		private AdWrapper _wrapper;

#if UNITY_EDITOR
		private AdSimulationController _adSimulation;
#endif

		public void Initialize(AdWrapper adWrapper)
		{
			_wrapper = adWrapper;

#if AD_WRAPPER
			// Invoked when the interstitial ad was loaded succesfully.
			IronSourceInterstitialEvents.onAdReadyEvent += OnReadyHandler;

			// Invoked when the initialization process has failed.
			IronSourceInterstitialEvents.onAdLoadFailedEvent += OnLoadFailedHandler;

			// Invoked when the Interstitial Ad Unit has opened. This is the impression indication. 
			IronSourceInterstitialEvents.onAdOpenedEvent += OnOpenHanler;

			// Invoked when end user clicked on the interstitial ad
			IronSourceInterstitialEvents.onAdClickedEvent += OnClickHanler;
			
			// Invoked before the interstitial ad was opened, and before the InterstitialOnAdOpenedEvent is reported.
			// This callback is not supported by all networks, and we recommend using it only if  
			// it's supported by all networks you included in your build. 
			IronSourceInterstitialEvents.onAdShowSucceededEvent += OnShowSuccesHandler;
			
			// Invoked when the ad failed to show.
			IronSourceInterstitialEvents.onAdShowFailedEvent += OnShowFailedHandler;

			// Invoked when the interstitial ad closed and the user went back to the application screen.
			IronSourceInterstitialEvents.onAdClosedEvent += OnClosedHandler;
#endif

#if UNITY_EDITOR
			_adSimulation = Menu.Get<AdSimulationController>();
#endif
		}

		public void Load()
		{
#if AD_WRAPPER
			IronSource.Agent.loadInterstitial();
#endif

#if UNITY_EDITOR
			StartCoroutine(DebugLoad());
#endif
		}

		public void Show(string placeName)
		{
			if (IsReady)
			{
#if AD_WRAPPER
				IronSource.Agent.showInterstitial(placeName);
#endif
				_placeName = placeName;

#if UNITY_EDITOR
				IsReady = false;
				_adSimulation
					.OnInterstitialClicked(OnDebugClickHandler)
					.OnInterstitialClosed(OnDebugCloseHandler)
					.OnInterstitialOpen(OnDebugOpenHandler)
					.ShowInterstitial(placeName, 3f);
#endif
			}
		}

		public void OnReady(InterstitialDelegate callback)
		{
			_onReady = callback;
		}

		public void OnOpened(InterstitialDelegate callback)
		{
			_onOpened = callback;
		}

		public void OnClosed(InterstitialDelegate callback)
		{
			_onClosed = callback;
		}

		public void OnShowFailed(InterstitialDelegate callback)
		{
			_onShowFailed = callback;
		}

		public void OnClicked(InterstitialDelegate callback)
		{
			_onClicked = callback;
		}

#if AD_WRAPPER
		private void OnReadyHandler(IronSourceAdInfo adInfo)
		{
			_onReady?.Invoke();
			_onReady = null;
			EventReady?.Invoke();

			ADebug.Verbose($"Video is Ready. Network: {adInfo.adNetwork}.", "[IronSourceInterstitial]");

			_isLoading = false;
			_tryCount = 5;
		}

		private void OnLoadFailedHandler(IronSourceError error)
		{
			_wrapper.Track(AdId.AdInterError, error.getCode(), _placeName);

			ADebug.Verbose($"Video load Failed." +
				$"Code: {error.getCode()}, " +
				$"Desc: {error.getDescription()}.", 
				"[IronSourceInterstitial]"
			);

			if (_isLoading && _tryCount <= 0)
			{
				return;
			}

			StartCoroutine(LoadAd());
		}

		private void OnOpenHanler(IronSourceAdInfo  adInfo)
		{
			_onOpened?.Invoke();
			_onOpened = null;

			EventOpened?.Invoke();

			
			_wrapper.Track(AdId.AdInterShow, "place", _placeName);

#if GAMEANALYTICS
			GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.Interstitial, MaxSdk.Version, _placeName);
#endif
			ADebug.Verbose($"Video is Showed. Network: {adInfo.adNetwork}.", "[IronSourceInterstitias]");
		}

		private void OnClickHanler(IronSourceAdInfo adInfo)
		{
			_onClicked?.Invoke();
			_onClicked = null;
			EventClicked?.Invoke();

			_wrapper.Track(AdId.AdInterClick, "place", _placeName);

#if GAMEANALYTICS
			GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.Interstitial, MaxSdk.Version, _placeName);
#endif
			ADebug.Verbose("Video is clicked.", "[IronSourceInterstitial]");
		}


		private void OnShowFailedHandler(IronSourceError error, IronSourceAdInfo adInfo)
		{
			_onShowFailed?.Invoke();
			_onShowFailed = null;

			_wrapper.Track(AdId.AdInterError, error.getErrorCode(), _placeName);

#if GAMEANALYTICS
			GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.Interstitial, MaxSdk.Version, _placeName);
#endif
			ADebug.Verbose($"Video show Failed. Code: {error.getErrorCode()}, Desc: {error.getDescription()}.", "[IronSourceInterstitial]");


			if (_isLoading && _tryCount <= 0)
			{
				return;
			}

			OnClosedHandler(adInfo);

			StartCoroutine(LoadAd());
		}

		private void OnClosedHandler(IronSourceAdInfo adInfo)
		{
			_onClosed?.Invoke();
			_onClosed = null;
			EventClosed?.Invoke();

			ADebug.Verbose("Closed.", "[IronSourceInterstitial]");

			StartCoroutine(LoadAd());
		}

		private void OnShowSuccesHandler(IronSourceAdInfo adInfo)
		{
			// do nothing
		}
#endif

		private IEnumerator LoadAd()
		{
			_isLoading = true;
			_tryCount--;

			yield return new WaitForSecondsRealtime(5f);

			Load();
		}

#if UNITY_EDITOR
		private IEnumerator DebugLoad()
		{
			yield return new WaitForSecondsRealtime(Random.Range(3f, 10f));

			IsReady = true;

			_onReady?.Invoke();
			_onReady = null;
			EventReady?.Invoke();

			_isLoading = false;
			_tryCount = 5;
		}

		private void OnDebugClickHandler()
		{
			_onClicked?.Invoke();
			_onClicked = null;
			EventClicked?.Invoke();
		}

		private void OnDebugOpenHandler()
		{
			_onOpened?.Invoke();
			_onOpened = null;
			EventOpened?.Invoke();
		}

		private void OnDebugCloseHandler()
		{
			_onClosed?.Invoke();
			_onClosed = null;
			EventClosed?.Invoke();

			StartCoroutine(DebugLoad());
		}
#endif
	}
}
#endif