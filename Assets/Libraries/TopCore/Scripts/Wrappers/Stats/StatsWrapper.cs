namespace TopCore
{
	using System;
	using System.Reflection;
	using System.Collections.Generic;
	using System.Collections;
	using UnityEngine;

#if UNITY_EDITOR
	using UnityEditor;
	using System.IO;
#endif
	
	[AddComponentMenu("DatsGames/Stats Wrapper")]
	public class StatsWrapper : MonoBehaviour
	{
	#region Public Variables

		/// <summary>
		/// Вызывается когда все рекламные адаптеры готовы к работе.
		/// </summary>
		public event Action EventReady;

	#endregion

	#region Private Variables

		public struct PendingItem<T> where T : System.Enum
		{
			public T id;
			public (string name, string value)[] properties;
		}

        private static StatsWrapper _current;
		private static StatsSettings _settings;
		private static bool _isReady;

		private static readonly List<IAdapter> _adapters = new List<IAdapter>();
		private static readonly List<ITracker> _trackers = new List<ITracker>();
		private static readonly List<ICurrencyTracker> _currencyTrackers = new List<ICurrencyTracker>();
		private static readonly List<IUserProperty> _userProperties = new List<IUserProperty>();
		private static readonly List<PendingItem<System.Enum>> _pendingList = new List<PendingItem<System.Enum>>();

	#endregion
		
	#region Getters / Setters

		public static bool isReady => _isReady;
		public static string version { get; } = "2.1";

        /// <summary>
		/// Референс на настройки.
		/// </summary>
		public static StatsSettings settings
		{
			get
			{
				if (_settings == null) Setup();
				ADebug.Assert(_settings == null, "Can't load StatsSettings!", "[StatsWrapper]");
				return _settings;
			}
			private set => _settings = value;
		}
		
	#endregion

	#region Unity Calls
	
		private void Awake()
		{
			_current = this;
			
#if AMPLITUDE
			Register<AmplitudeAdapter>();
#endif

#if FACEBOOK
			Register<FacebookAdapter>();
#endif

#if FIREBASE
			Register<FirebaseAdapter>();
#endif

#if GAMEANALYTICS
			Register<GameAnalyticsAdapter>();
#endif

#if APPMETRICA
			Register<AppMetricaAdapter>();
#endif

#if TINYSAUCE
			Register<TinySauceAdapter>();
#endif

			StartCoroutine(WaitForInitialization());
			InitializeAdapters();
		}

		private void OnDestroy()
		{
			_current = null;
		}
	
	#endregion

	#region Public Methods

		/// <summary>
		/// Возвращает адаптер по AdapterId.
		/// </summary>
		/// <param name="aAdapterId">Идентификатор адаптера.</param>
		public static IAdapter GetAdapter(AdapterId aAdapterId)
		{
			return _adapters.Find(x => x.Id == aAdapterId);
		}

		/// <summary>
		/// Метод-обертка для унификации начала игры.
		/// </summary>
		public static void GameStarted()
		{
			Track(TrackId.GameStarted);
			if (PlayerPrefs.GetInt("first_launch", 0) == 0)
			{
				// Трекаем первый запуск приложения.
				PlayerPrefs.SetInt("first_launch", 1);
				Track(TrackId.FirstLaunch);
			}
		}

		/// <summary>
		/// Метод-обертка для унификации начала уровня.
		/// </summary>
		public static void LevelStarted()
		{
			Track(TrackId.LevelStarted);
		}

		/// <summary>
		/// Метод-обертка для уницикации начала уровня.
		/// </summary>
		/// <param name="aLevel">Номер уровня.</param>
		public static void LevelStarted(int aLevel)
		{
			Track(TrackId.LevelStarted, "level", aLevel);
		}

		/// <summary>
		/// Метод-обертка для унификации успешного завершения уровня.
		/// </summary>
		public static void LevelCompleted()
		{
			Track(TrackId.LevelCompleted);
		}

		/// <summary>
		/// Метод-обертка для унификации успешного завершения уровня.
		/// </summary>
		/// <param name="aLevel">Номер уровня.</param>
		public static void LevelCompleted(int aLevel)
		{
			Track(TrackId.LevelCompleted, "level", aLevel);
		}

		/// <summary>
		/// Метод-обертка для унификации успешного завершения уровня.
		/// </summary>
		/// <param name="aScore">Очки заработанные за уровень.</param>
		public static void LevelCompleted(float aScore)
		{
			Track(TrackId.LevelCompleted, "score", aScore);
		}

		/// <summary>
		/// Метод-обертка для унификации успешного завершения уровня.
		/// </summary>
		/// <param name="aScore">Количество заработаных очков.</param>
		/// <param name="aLevel">Номер уровня.</param>
		public static void LevelCompleted(int aLevel, float aScore)
		{
			Track(TrackId.LevelCompleted, new [] 
			{
				(name: "level", value: aLevel.ToString()),
				(name: "score", value: aScore.ToString())
			});
		}

		/// <summary>
		/// Метод-обертка для унификации неуспешного завершения уровня.
		/// </summary>
		public static void LevelFailed()
		{
			Track(TrackId.LevelFailed);
		}

		/// <summary>
		/// Метод-обертка для унификации неуспешного завершения уровня.
		/// </summary>
		/// <param name="aLevel">Номер уровня.</param>
		public static void LevelFailed(int aLevel)
		{
			Track(TrackId.LevelFailed, "level", aLevel);
		}

		/// <summary>
		/// Метод-обертка для унификации неуспешного завершения уровня.
		/// </summary>
		/// <param name="aScore">Количество заработанных очков.</param>
		public static void LevelFailed(float aScore)
		{
			Track(TrackId.LevelFailed, "score", aScore);
		}

		/// <summary>
		/// Метод-обертка для унификации неуспешного завершения уровня.
		/// </summary>
		/// <param name="aLevel">Номер уровня.</param>
		/// <param name="aScore">Количество заработанных очков.</param>
		public static void LevelFailed(int aLevel, float aScore)
		{
			Track(TrackId.LevelFailed, new []
			{
				(name: "level", value: aLevel.ToString()),
				(name: "score", value: aScore.ToString())
			});
		}

		/// <summary>
		/// Отправляет любую статистику.
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <typeparam name="T">enum</typeparam>
		public static void Track<T>(T aId) where T : System.Enum
		{
			if (!_isReady)
			{
				Pending(aId);
				return;
			}

			for (int i = 0, n = _trackers.Count; i < n; i++)
			{
				_trackers[i].Track(aId);
			}

			ADebug.Verbose($"Sent <b>{aId.ToString()}</b>.", "[StatsWrapper]");
		}

		/// <summary>
		/// Отправляет любую статистику в связке `имя`=`значение` (например level=1)
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <param name="aName">имя.</param>
		/// <param name="aValue">Значение.</param>
		/// <typeparam name="T">enum</typeparam>
		public static void Track<T>(T aId, string aName, object aValue) where T : System.Enum
		{
			if (!_isReady)
			{
				Pending(aId, aName, aValue);
				return;
			}

			for (int i = 0, n = _trackers.Count; i < n; i++)
			{
				_trackers[i].Track(aId, aName, aValue);
			}

            ADebug.Verbose($"Sent <b>{aId.ToString()}</b> ({aName}={aValue})", "[StatsWrapper]");
		}
		
		//public static void TrackWithTime<T>(T aId, string aName, object aValue, int timeSpent) where T : System.Enum
		//{
		//	if (!_isReady)
		//	{
		//		Pending(aId, aName, aValue);
		//		return;
		//	}
			
		//	for (int i = 0, n = _trackers.Count; i < n; i++)
		//	{
		//		_trackers[i].TrackWithTime(aId, aName, aValue, timeSpent);
		//	}
			
  //          ADebug.Verbose($"Sent <b>{aId.ToString()}</b> ({aName}={aValue})", "[StatsWrapper]");
		//}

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
		public static void Track<T>(T aId, (string name, string value)[] aProperties) where T : System.Enum
		{
			if (!_isReady)
			{
				Pending(aId, aProperties);
				return;
			}

			for (int i = 0, n = _trackers.Count; i < n; i++)
			{
				_trackers[i].Track(aId, aProperties);
			}

			if (ADebug.verbosity == Verbosity.Verbose)
			{
				var arr = new string[aProperties.Length];
				for (int i = 0, n = aProperties.Length; i < n; i++)
				{
					arr[i] = $"{aProperties[i].name}={aProperties[i].value}";
				}

				var str = string.Join(",", arr);
                ADebug.Verbose($"Sent <b>{aId.ToString()}</b> ({str})", "[StatsWrapper]");
			}
		}
		
		//public static void ResourceTakeTrack(string currencyType, int amount, string itemType, string itemID)
		//{
		//	for (int i = 0, n = _trackers.Count; i < n; i++)
		//	{
		//		_trackers[i].ResourceTakeTrack(currencyType, amount, itemType, itemID);
		//	}
		//}
		
		//public static void ResourceGiveTrack(string currencyType, int amount, string itemType, string itemID)
		//{
		//	for (int i = 0, n = _trackers.Count; i < n; i++)
		//	{
		//		_trackers[i].ResourceGiveTrack(currencyType, amount, itemType, itemID);
		//	}
		//}

		//public static void OnIAPPurchase(string currencyCode, int amount, string itemType, string itemID, string cartType)
		//{
		//	for (int i = 0, n = _trackers.Count; i < n; i++)
		//	{
		//		_trackers[i].OnIAPPurchase(currencyCode, amount, itemType, itemID, cartType);
		//	}

		//	//AFSendInAppEvent(currencyCode, amount / 100f, itemType, itemID);
		//}

		/// <summary>
		/// Отправляет информацию о количестве потраченных виртуальных денег (монеты, гемы и т.п.).
		/// </summary>
		/// <param name="aItemName">Имя покупаемого предмета.</param>
		/// <param name="aCost">Цена.</param>
		/// <param name="aCurrency">Внутриигровая валюта.</param>
		public static void Spent(string aItemName, int aCost, string aCurrency = "coin")
		{
			for (int i = 0, n = _currencyTrackers.Count; i < n; i++)
			{
				_currencyTrackers[i].Spent(aItemName, aCost, aCurrency);
			}

            ADebug.Verbose($"Spent: {aCost} ({aCurrency}) on <b>{aItemName}</b>.", "[StatsWrapper]");
		}

        public static void OnIAPPurchase(string currencyCode, int amount, string itemType, string itemID, string cartType)
        {
            for (int i = 0, n = _trackers.Count; i < n; i++)
            {
                _trackers[i].OnIAPPurchase(currencyCode, amount, itemType, itemID, cartType);
            }

            //AFSendInAppEvent(currencyCode, amount / 100f, itemType, itemID);
        }

		/// <summary>
		/// Устанавливает уникальное значение для текущего пользователя.
		/// Полезно для проведения A/B тестов чтобы помечать пользователей.
		/// </summary>
		/// <param name="aKey">Ключ.</param>
		/// <param name="aValue">Значение.</param>
		public static void SetUserProperty(string aKey, string aValue)
		{
			for (int i = 0, n = _userProperties.Count; i < n; i++)
			{
				_userProperties[i].SetUserProperty(aKey, aValue);
			}

            ADebug.Verbose($"SetUserProperty: `{aValue}`=`{aValue}`", "[StatsWrapper]");
		}
		
	#endregion

	#region Private Methods

		/// <summary>
		/// Запускает процесс инициализации адаптеров.
		/// </summary>
		private void InitializeAdapters()
		{
			for (int i = 0, n = _adapters.Count; i < n; i++)
			{
				_adapters[i].Initialize();
			}
		}

		/// <summary>
		/// Регистрирует адаптер в обертке.
		/// </summary>
		/// <typeparam name="T"></typeparam>
		private void Register<T>()
		{
			ConstructorInfo constructor = typeof(T).GetConstructor(Type.EmptyTypes);
			var adapter = (IAdapter) constructor.Invoke(null);
            ADebug.Assert(adapter is null, $"Adapter {adapter.GetType().ToString()} not implements the IAdapter interface.");
			_adapters.Add(adapter);

			if (adapter is ITracker tracker)
			{
				_trackers.Add(tracker);
			}

			if (adapter is ICurrencyTracker currencyTracker)
			{
				_currencyTrackers.Add(currencyTracker);
			}

			if (adapter is IUserProperty userProperty)
			{
				_userProperties.Add(userProperty);
			}
		}

		/// <summary>
		/// Добавляет отправляемое событие в список ожидания.
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		public static void Pending<T>(T aId) where T : System.Enum
		{
			_pendingList.Add(new PendingItem<System.Enum>
			{
				id = aId,
				properties = null
			});
		}

		/// <summary>
		/// Добавляет отправляемое событие в список ожидания.
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <param name="aName">Имя параметра.</param>
		/// <param name="aValue">Значение параметра.</param>
		public static void Pending<T>(T aId, string aName, object aValue) where T : System.Enum
		{
			_pendingList.Add(new PendingItem<System.Enum>
			{
				id = aId,
				properties = new (string name, string value)[]
				{
					(name: aName, value: aValue.ToString())
				}
			});
		}

		/// <summary>
		/// Добавляет отправляемое событие в список ожидания.
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <param name="aProperties">Список параметров.</param>
		public static void Pending<T>(T aId, (string name, string value)[] aProperties) where T : System.Enum
		{
			_pendingList.Add(new PendingItem<System.Enum>
			{
				id = aId,
				properties = aProperties
			});
		}

		/// <summary>
		/// 
		/// </summary>
		private static void ApplyPending()
		{
			if (!_isReady || _pendingList.Count == 0) return;

			// Перемещаем все данные из листа ожидания во временный список.
			// Т.к. при попытке отправки, они могут быть повторно добавлены в список ожидания.
			var backup = new List<PendingItem<System.Enum>>();
			for (int i = 0, n = _pendingList.Count; i < n; i++)
			{
				backup.Add(_pendingList[i]);
			}

			_pendingList.Clear();

			// Выполняем отправку событий из временного списка.
			for (int i = 0, n = backup.Count; i < n; i++)
			{
				if (backup[i].properties is object)
				{
					Track(backup[i].id, backup[i].properties);
				}
				else
				{
					Track(backup[i].id);
				}
			}
		}
		
		private static void Setup()
		{
			try
			{
				_settings = (StatsSettings) Resources.Load("DatsGames/StatsSettings", typeof(StatsSettings));
#if UNITY_EDITOR
				if (_settings == null)
				{
					// If the settings asset doesn't exist, then create it. We require a resources folder.
					if (!Directory.Exists(Application.dataPath + "/Resources"))
					{
						Directory.CreateDirectory(Application.dataPath + "/Resources");
					}

					if (!Directory.Exists(Application.dataPath + "/Resources/DatsGames"))
					{
						Directory.CreateDirectory(Application.dataPath + "/Resources/DatsGames");
                        ADebug.Warning("`Resources/DatsGames` folder is required to store settings. It was created!", "[StatsWrapper]");
					}

					const string path = "Assets/Resources/DatsGames/StatsSettings.asset";

					if (File.Exists(path))
					{
						AssetDatabase.DeleteAsset(path);
						AssetDatabase.Refresh();
					}

					var asset = ScriptableObject.CreateInstance<StatsSettings>();
					AssetDatabase.CreateAsset(asset, path);
					AssetDatabase.Refresh();

					AssetDatabase.SaveAssets();
                    ADebug.Warning("Settings file didn't exist and was created.", "[StatsWrapper]");
					Selection.activeObject = asset;

					_settings = asset;
				}
#endif
			}
			catch(System.Exception aException)
			{
                ADebug.Error($"Error getting Settings: {aException}", "[StatsWrapper]");
			}
		}

		private IEnumerator WaitForInitialization()
		{
			for (int i = 0, n = _adapters.Count; i < n; i++)
			{
				while (!_adapters[i].IsReady)
				{
					// Wait for adapter.
					yield return null;
				}
			}

			_isReady = true;
			ApplyPending();
			EventReady?.Invoke();
		}

	#endregion
	}
}
