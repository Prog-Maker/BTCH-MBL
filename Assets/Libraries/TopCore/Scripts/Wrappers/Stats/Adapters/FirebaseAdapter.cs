namespace TopCore
{
#if FIREBASE
	using UnityEngine;
	using Firebase;

	public class FirebaseAdapter : IAdapter, ITracker, ICurrencyTracker
	{
	#region Private Variables

		private bool _isReady;

	#endregion

	#region IAdapter

		public void Initialize()
		{
			Firebase.FirebaseApp.CheckAndFixDependenciesAsync()
				.ContinueWith(task =>
				{
					if (task.Result == Firebase.DependencyStatus.Available)
					{
						// _firebase = Firebase.FirebaseApp.DefaultInstance;
						_isReady = true;
						ADebug.Verbose("Initialized!", "[FirebaseAdapter]");
					}
					else
					{
						A.Error($"Could not resolve all Firebase dependencies: {task.Result}", "[FirebaseAdapter]");
					}
				});
		}

		public AdapterId Id => AdapterId.Firebase;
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

	#region ITracker

		/// <summary>
		/// Отправляет любую статистику.
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <typeparam name="T">enum</typeparam>
		public void Track<T>(T aId) where T : System.Enum
		{
			if (!_isReady) return;
			Firebase.Analytics.FirebaseAnalytics.LogEvent(aId.ToString());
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
			
			var parameters = new Firebase.Analytics.Parameter[aProperties.Length];
			for (int i = 0, n = aProperties.Length; i < n; i++)
			{
				parameters[i] = new Firebase.Analytics.Parameter(aProperties[i].name, aProperties[i].value);
			}

			Firebase.Analytics.FirebaseAnalytics.LogEvent(aId.ToString(), parameters);
		}

        public void OnIAPPurchase(string currencyCode, int amount, string itemType, string itemID, string cartType)
        {
            
        }

        #endregion

	#region ICurrencyTracker

		/// <summary>
		/// Отправляет информацию о количестве потраченных виртуальных денег (монеты, гемы и т.п.).
		/// </summary>
		/// <param name="aItemName">Имя покупаемого предмета.</param>
		/// <param name="aCost">Цена.</param>
		/// <param name="aCurrency">Внутриигровая валюта.</param>
		public void Spent(string aItemName, int aCost, string aCurrency = "coin")
		{
			if (!_isReady) return;

			Firebase.Analytics.Parameter[] parameters = {
				new Firebase.Analytics.Parameter(Firebase.Analytics.FirebaseAnalytics.ParameterItemName, aItemName),
				new Firebase.Analytics.Parameter(Firebase.Analytics.FirebaseAnalytics.ParameterValue, aCost),
				new Firebase.Analytics.Parameter(Firebase.Analytics.FirebaseAnalytics.ParameterVirtualCurrencyName, aCurrency),
			};

			Firebase.Analytics.FirebaseAnalytics.LogEvent(
				Firebase.Analytics.FirebaseAnalytics.EventSpendVirtualCurrency, 
				parameters
			);
		}

	#endregion
	}
#endif
}