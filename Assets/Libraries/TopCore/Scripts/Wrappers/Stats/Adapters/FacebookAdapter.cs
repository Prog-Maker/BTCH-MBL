namespace TopCore
{
#if FACEBOOK
	using UnityEngine;
	using Facebook.Unity;

	public class FacebookAdapter : IAdapter
	{
	#region Private Variables

		private bool _isReady;

	#endregion

	#region IAdapter

		public void Initialize()
		{
			FB.Init(InitCompleteHandler, HideUnityHandler);
		}

		public AdapterId Id => AdapterId.Facebook;
		public bool IsReady => _isReady;

		public long SessionId
		{
			get => Random.Range(1000, 9999);
		}

		public string DeviceId
		{
			get => "<Undefined>";
		}

	#endregion

	#region Event Handlers

		private void InitCompleteHandler()
		{
			ADebug.Verbose($"IsLoggedIn='{FB.IsLoggedIn}' IsInitialized='{FB.IsInitialized}', AppID='{FB.AppId}'", "[FacebookAdapter]");
			_isReady = true;
		}

		private void HideUnityHandler(bool aIsGameShown)
		{
            ADebug.Verbose($"Success Response: HideUnityHandler Called {aIsGameShown}", "[FacebookAdapter]");
		}

	#endregion
	}
#endif
}