namespace TopCore
{
	using UnityEngine;

	public class AdSettings : ScriptableObject
	{
		[System.Serializable]
		public struct PlatformKey
		{
			public string rewarded;
			public string interstitial;
			public string banner;
		}

		[HideInInspector]
		public bool trackStats = true;

		[HideInInspector]
		public PlatformKey ios;

		[HideInInspector]
		public PlatformKey android;

		[HideInInspector]
		public bool isUseDelayBetweenInterstitials = false;

		[HideInInspector]
		public float delayBetweenInterstitials = 25.0f;
	}
}