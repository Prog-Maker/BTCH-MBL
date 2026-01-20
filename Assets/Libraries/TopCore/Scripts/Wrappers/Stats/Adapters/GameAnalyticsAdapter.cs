namespace TopCore
{
#if GAMEANALYTICS
	using UnityEngine;
	using GameAnalyticsSDK;

	public class GameAnalyticsAdapter : IAdapter, ITracker, IUserProperty, IGameAnalyticsATTListener
	{
	#region Private Variables

		private bool _isReady;
		private string _adapterName = "[GameAnalyticsAdapter]";

	#endregion

	#region IAdapter

		public void Initialize()
		{
			if(Application.platform == RuntimePlatform.IPhonePlayer)
			{
				GameAnalytics.RequestTrackingAuthorization(this);
			}
			else
			{
				InitializeInternal();
			}
		}

		public AdapterId Id => AdapterId.GameAnalytics;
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

	#region ITrack

		/// <summary>
		/// Отправляет любую статистику.
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <typeparam name="T">enum</typeparam>
		public void Track<T>(T aId) where T : System.Enum
		{
			if (!_isReady) return;
			GameAnalytics.NewDesignEvent(aId.ToString());
		}

		/// <summary>
		/// Отправляет любую статистику в связке `имя`=`значение` (например level=1)
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <param name="aName">имя.</param>
		/// <param name="aValue">Значение.</param>
		/// <typeparam name="T">enum</typeparam>
		public void Track<T>(T aId, string aName, object aValue) where T : System.Enum
		{
			Track<T>(aId, new [] { (name: aName, value: aValue.ToString()) });
		}

		/// <summary>
		/// Отправляет любую статистику в виде массива значений. Например:
		/// 
		/// Track(TrackId.MyEventName, new [] 
		/// {
		///		(name: "code", value: errCode),
		/// 	(name: "place", value: "tryNewWeapon")
		/// });
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <param name="aProperties">Список значений.</param>
		public void Track<T>(T aId, (string name, string value)[] aProperties) where T : System.Enum
		{
			if (!_isReady) return;
			
			var arr = new string[aProperties.Length];
			for (int i = 0, n = aProperties.Length; i < n; i++)
			{
				arr[i] = $"{aProperties[i].name}{aProperties[i].value}";
			}

			var str = string.Join(":", arr);
			GameAnalytics.NewDesignEvent($"{aId.ToString()}:{str}");
		}

        public void OnIAPPurchase(string currencyCode, int amount, string itemType, string itemID, string cartType)
        {
            
        }

        #endregion

	#region IUserProperty

		/// <summary>
		/// Устанавливает уникальное значение для текущего пользователя.
		/// Полезно для проведения A/B тестов чтобы помечать пользователей.
		/// </summary>
		/// <param name="aKey">Ключ.</param>
		/// <param name="aValue">Значение.</param>
		public void SetUserProperty(string aKey, string aValue)
		{
			if (!_isReady) return;

			if (aKey.Equals("1"))
			{
				GameAnalytics.SetCustomDimension01(aValue);
			}
			else if (aKey.Equals("2"))
			{
				GameAnalytics.SetCustomDimension02(aValue);
			}
			else if (aKey.Equals("3"))
			{
				GameAnalytics.SetCustomDimension03(aValue);
			}
			else
			{
				ADebug.Warning($"Dimension `{aKey}` not available!", _adapterName);
			}
		}

	#endregion

	#region IGameAnalyticsATTListener Implementation

		public void GameAnalyticsATTListenerNotDetermined()
		{
			InitializeInternal();
			ADebug.Verbose("ATT Not Determined.", _adapterName);
		}

		public void GameAnalyticsATTListenerRestricted()
		{
			InitializeInternal();
			ADebug.Verbose("ATT Restricted.", _adapterName);
		}

		public void GameAnalyticsATTListenerDenied()
		{
			InitializeInternal();
			ADebug.Verbose("ATT Denied.", _adapterName);
		}

		public void GameAnalyticsATTListenerAuthorized()
		{
			InitializeInternal();
			ADebug.Verbose("ATT Authorized.", _adapterName);
		}

	#endregion

	#region Private Methods

		private void InitializeInternal()
		{
			GameAnalytics.Initialize();
			_isReady = true;
		}

	#endregion
	}
#endif
}