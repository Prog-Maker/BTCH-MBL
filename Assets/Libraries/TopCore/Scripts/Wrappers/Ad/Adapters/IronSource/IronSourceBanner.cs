#if IRON_SOURCE
using System.Collections;
using TopCore.UI;
using UnityEngine;

namespace DatsGames
{
	public class IronSourceBanner : MonoBehaviour
	{
		public bool IsReady {get; private set;}

#if AD_WRAPPER
		private int _tryCount = 5;
		private bool _isTryingToLoad;
#endif

#if UNITY_EDITOR
		private AdSimulationController _adSimulation;
#endif
		
		public void Initialize()
		{
#if AD_WRAPPER
			IronSourceBannerEvents.onAdLoadedEvent += OnAddLoadedHandler;
			IronSourceBannerEvents.onAdLoadFailedEvent += OnAddLoadFailedHandler;
			IronSourceBannerEvents.onAdClickedEvent += OnBannerOnAdClickedHandler;
#endif

#if UNITY_EDITOR
			_adSimulation = Menu.Get<AdSimulationController>();
#endif
		}

		public void Load()
		{
#if AD_WRAPPER
			IronSource.Agent.loadBanner(IronSourceBannerSize.BANNER, IronSourceBannerPosition.BOTTOM);
#endif

#if UNITY_EDITOR
			StartCoroutine(DebugLoad());
#endif
		}

		public void Show()
		{
#if AD_WRAPPER
			if(IsReady)
			{
				IronSource.Agent.displayBanner();
			}
#endif

#if UNITY_EDITOR
			_adSimulation.ShowBanner();
#endif
		}

		public void Hide()
		{
#if AD_WRAPPER
			IronSource.Agent.hideBanner();	
#endif

#if UNITY_EDITOR
			_adSimulation.HideBanner();
#endif
		}

		public void DestroyBanner()
		{
#if AD_WRAPPER
			IronSource.Agent.destroyBanner();
#endif
			Destroy(gameObject);
		}

#if AD_WRAPPER
		private void OnAddLoadedHandler(IronSourceAdInfo adInfo)
		{
			_tryCount = 5;
			IsReady = true;
			Show();
		}
		private void OnAddLoadFailedHandler(IronSourceError error)
		{
			if (_isTryingToLoad || _tryCount <= 0)
			{
				return;
			}

			IronSourceBannerEvents.onAdLoadFailedEvent -= OnAddLoadFailedHandler;

			StartCoroutine(RepeatLoad());
		}

		private void OnBannerOnAdClickedHandler(IronSourceAdInfo adInfo) 
		{
		}


		private IEnumerator RepeatLoad()
		{
			_isTryingToLoad = true;

			yield return new WaitForSecondsRealtime(5f);

			_tryCount--;

			IronSourceBannerEvents.onAdLoadFailedEvent += OnAddLoadFailedHandler;
			_isTryingToLoad = false;
			IronSource.Agent.loadBanner(IronSourceBannerSize.BANNER, IronSourceBannerPosition.BOTTOM);
		}
#endif

#if UNITY_EDITOR
		private IEnumerator DebugLoad()
		{
			yield return new WaitForSecondsRealtime(Random.Range(5f, 10f));

			IsReady = true;

			Show();
		}
#endif
	}
}
#endif