#if IRON_SOURCE
using System.Collections;
using System.Collections.Generic;
using TMPro;
using TopCore.UI;
using UnityEngine;
using static DatsGames.AdRewarded;

namespace DatsGames
{
	public class IronSourceRewarded : MonoBehaviour
	{
		public event RewardedDelegate EventReady;
		public event RewardedDelegate EventOpened;
		public event RewardedDelegate EventClosed;
		public event RewardedDelegate EventSuccess;
		public event RewardedDelegate EventFailure;
		public event RewardedDelegate EventClicked;

#if UNITY_EDITOR
		public bool IsReady {get; private set;}
#elif !UNITY_EDITOR && AD_WRAPPER
		public bool IsReady => IronSource.Agent.isRewardedVideoAvailable();
#endif

		private AdWrapper _wrapper;
		private List<RewardedDelegate> _onReady = new List<RewardedDelegate>();
		private RewardedDelegate _onOpened;
		private RewardedDelegate _onClosed;
		private RewardedDelegate _onSuccess;
		private RewardedDelegate _onClicked;
		private RewardedDelegate _onFaulure;

#if AD_WRAPPER
		private bool _isLoading;
		private string _selfName = "[IronSourceRewarded]";
		private int _tryCount = 5;
#endif
		private string _placeName;
		private bool _isSuccess;

#if UNITY_EDITOR
		private AdSimulationController _adSimulation;
#endif

		public void Initialize(AdWrapper wrapper)
		{
			_wrapper = wrapper;

#if AD_WRAPPER
			IronSourceRewardedVideoEvents.onAdOpenedEvent += RewardedVideoOnAdOpenedEvent;
			IronSourceRewardedVideoEvents.onAdClosedEvent += RewardedVideoOnAdClosedEvent;
			IronSourceRewardedVideoEvents.onAdAvailableEvent += RewardedVideoOnAdAvailable;
			IronSourceRewardedVideoEvents.onAdUnavailableEvent += RewardedVideoOnAdUnavailable;
			IronSourceRewardedVideoEvents.onAdShowFailedEvent += RewardedVideoOnAdShowFailedEvent;
			IronSourceRewardedVideoEvents.onAdRewardedEvent += RewardedVideoOnAdRewardedEvent;
			IronSourceRewardedVideoEvents.onAdClickedEvent += RewardedVideoOnAdClickedEvent;
#endif
		
#if UNITY_EDITOR
			_adSimulation = Menu.Get<AdSimulationController>();
#endif
		}

		public void Show(string placeName)
		{
			_placeName = placeName;
			_isSuccess = false;

			if (IsReady)
			{
#if AD_WRAPPER
				IronSource.Agent.showRewardedVideo();
#endif

#if UNITY_EDITOR
				IsReady = false;
				_adSimulation
					.OnRewardClick(OnDebugClickHandler)
					.OnRewardSuccess(OnDebugClaim)
					.OnRewardOpen(OnDebugOpenHandler)
					.OnRewardClosed(OnDebugCloseHandler)
					.ShowRewarded(_placeName);
#endif
			}
		}

		public void Load()
		{
#if AD_WRAPPER
			IronSource.Agent.loadRewardedVideo();
#endif

#if UNITY_EDITOR
			StartCoroutine(DebugLoad());
#endif
		}

		public void OnReady(RewardedDelegate callback)
		{
			_onReady.Add(callback);
		}

		public void OnOpen(RewardedDelegate callback)
		{
			_onOpened = callback;
		}

		public void OnClosed(RewardedDelegate callback)
		{
			_onClosed = callback;
		}

		public void OnSucces(RewardedDelegate callback)
		{
			_onSuccess = callback;
		}

		public void OnClick(RewardedDelegate callback)
		{
			_onClicked = callback;
		}

		public void OnFailure(RewardedDelegate callback)
		{
			_onFaulure = callback;
		}
		

#if AD_WRAPPER
		/************* RewardedVideo AdInfo Delegates *************/
		// Indicates that there’s an available ad.
		// The adInfo object includes information about the ad that was loaded successfully
		// This replaces the RewardedVideoAvailabilityChangedEvent(true) event
		private void RewardedVideoOnAdAvailable(IronSourceAdInfo adInfo)
		{
			_isLoading = false;
			_tryCount = 5;

			foreach(var callback in _onReady)
			{
				callback?.Invoke();
			}
			_onReady.Clear();

			EventReady?.Invoke();

			ADebug.Verbose($"Video is ready.", _selfName);
		}

		// Indicates that no ads are available to be displayed
		// This replaces the RewardedVideoAvailabilityChangedEvent(false) event
		private void RewardedVideoOnAdUnavailable()
		{
			_wrapper.Track(AdId.AdRewardError);
			ADebug.Verbose($"Video is unavailable", _selfName);

			if (_isLoading || _tryCount < 0)
			{
				return;
			}

			StartCoroutine(LoadAd());
		}
		// The Rewarded Video ad view has opened. Your activity will loose focus.
		private void RewardedVideoOnAdOpenedEvent(IronSourceAdInfo adInfo)
		{
			_onOpened?.Invoke();
			_onOpened = null;
			EventOpened?.Invoke();

			
			_wrapper.Track(AdId.AdRewardShow, "place", _placeName);

	#if GAMEANALYTICS
			GameAnalytics.StartTimer(_placeName);
	#endif
			ADebug.Verbose($"Video is Started. AdUnitId: {_placeName}", _selfName);
		}

		// The Rewarded Video ad view is about to be closed. Your activity will regain its focus.
		private void RewardedVideoOnAdClosedEvent(IronSourceAdInfo adInfo)
		{
			if (_isSuccess)
			{
				_onSuccess?.Invoke();
				_onSuccess = null;
				EventSuccess?.Invoke();

	#if GAMEANALYTICS
				GameAnalytics.NewAdEvent(GAAdAction.RewardReceived, GAAdType.RewardedVideo, MaxSdk.Version, _placeName);
	#endif
			}
			else
			{
				_onFaulure?.Invoke();
				_onFaulure = null;
				EventFailure?.Invoke();
			}

			_onClosed?.Invoke();
			_onClosed = null;
			EventClosed?.Invoke();

	#if GAMEANALYTICS
			GameAnalytics.StopTimer(_placeName);
			long elapsedTime = GameAnalytics.StopTimer(_placeName);
			GameAnalytics.NewAdEvent(GAAdAction.Show, GAAdType.RewardedVideo, MaxSdk.Version, _placeName, elapsedTime);
	#endif
			ADebug.Verbose("Closed.", _selfName);

			Load();
		}
		// The user completed to watch the video, and should be rewarded.
		// The placement parameter will include the reward data.
		// When using server-to-server callbacks, you may ignore this event and wait for the ironSource server callback.
		private void RewardedVideoOnAdRewardedEvent(IronSourcePlacement placement, IronSourceAdInfo adInfo)
		{
			_isSuccess = true;
		}

		// The rewarded video ad was failed to show.
		private void RewardedVideoOnAdShowFailedEvent(IronSourceError error, IronSourceAdInfo adInfo)
		{
			_wrapper.Track(AdId.AdRewardError, "place", _placeName);

	#if GAMEANALYTICS
			GameAnalytics.NewAdEvent(GAAdAction.FailedShow, GAAdType.RewardedVideo, MaxSdk.Version, _placeName);
	#endif
			ADebug.Verbose($"Video show failed. Code: {error.getCode()}, Unit Id: {adInfo.adNetwork}.", _selfName);

			RewardedVideoOnAdClosedEvent(adInfo);
		}

		// Invoked when the video ad was clicked.
		// This callback is not supported by all networks, and we recommend using it only if
		// it’s supported by all networks you included in your build.
		private void RewardedVideoOnAdClickedEvent(IronSourcePlacement placement, IronSourceAdInfo adInfo)
		{
			_onClicked?.Invoke();
			_onClicked = null;
			EventClicked?.Invoke();

			_wrapper.Track(AdId.AdRewardClick, "place", _placeName);

	#if GAMEANALYTICS
			GameAnalytics.NewAdEvent(GAAdAction.Clicked, GAAdType.RewardedVideo, MaxSdk.Version, _placeName);
	#endif
			ADebug.Verbose($"Video is Clicked. AdUnitId: {adInfo.adNetwork}.", _selfName);
		}

#endif
		private IEnumerator LoadAd()
		{
#if AD_WRAPPER
			_isLoading = true;
			_tryCount--;
#endif

			yield return new WaitForSecondsRealtime(5f);

			Load();
		}

#if UNITY_EDITOR
		private IEnumerator DebugLoad()
		{
			yield return new WaitForSecondsRealtime(Random.Range(2f, 10f));

			IsReady = true;


			foreach(var callback in _onReady)
			{
				callback?.Invoke();
			}
			_onReady.Clear();
			EventReady?.Invoke();
			
	#if AD_WRAPPER
			_isLoading = false;
			_tryCount = 5;
	#endif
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
			if (_isSuccess)
			{
				_onSuccess?.Invoke();
				_onSuccess = null;
				EventSuccess?.Invoke();
			}
			else
			{
				_onFaulure?.Invoke();
				_onFaulure = null;
				EventFailure?.Invoke();
			}

			_onClosed?.Invoke();
			_onClosed = null;
			EventClosed?.Invoke();

			StartCoroutine(DebugLoad());
		}

		private void OnDebugClaim()
		{
			_isSuccess = true;
		}
#endif
	}
}	
#endif
