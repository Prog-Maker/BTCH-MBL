namespace TopCore
{
#if AMPLITUDE
	using UnityEngine;
	using System.Collections.Generic;

	public class AmplitudeAdapter : IAdapter, ITracker, IUserProperty
	{
	#region Private Variables

		private bool _isReady;

	#endregion

	#region IAdapter

		public void Initialize()
		{
			try
			{
				Amplitude amplitude = Amplitude.Instance;
				amplitude.logging = StatsWrapper.settings.debugMode;
				amplitude.init(StatsWrapper.settings.apiKey);
				_isReady = true;
			}
			catch (System.Exception aException)
			{
				ADebug.Warning(aException);
			}
		}

		public AdapterId Id => AdapterId.Amplitude;
		public bool IsReady => _isReady;

		public long SessionId
		{
			get => (_isReady)
				? Amplitude.Instance.getSessionId()
				: Random.Range(1000, 9999);
		}

		public string DeviceId
		{
			get => (_isReady)
				? Amplitude.Instance.getDeviceId()
				: "<Undefined>";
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
			Debug.Log($"Amplitude Track: aId = {aId.ToString()} _isReady = {_isReady}");
			if (!_isReady) return;
			Amplitude.Instance.logEvent(aId.ToString());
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
			
			var dict = new Dictionary<string, object>();
			for (int i = 0, n = aProperties.Length; i < n; i++)
			{
				dict.Add(aProperties[i].name, aProperties[i].value);
			}

			Amplitude.Instance.logEvent(aId.ToString(), dict);
		}

        public void OnIAPPurchase(string currencyCode, int amount, string itemType, string itemId, string cartType)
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
			Amplitude.Instance.setOnceUserProperty(aKey, aValue);
		}

	#endregion
	}
#endif
}