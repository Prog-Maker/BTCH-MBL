using System.Collections.Generic;

namespace TopCore
{
#if TINYSAUCE
	using UnityEngine;

	public class TinySauceAdapter : IAdapter, ITracker
	{
	#region Private Variables

		private bool _isReady;

	#endregion

	#region IAdapter

		public void Initialize()
		{
			_isReady = true;
		}

		public AdapterId Id => AdapterId.TinySauce;
		public bool IsReady => _isReady;
		public long SessionId => Random.Range(1000, 9999);
		public string DeviceId => "<Undefined>";

	#endregion

	#region ITrack

		/// <summary>
		/// Отправляет любую статистику.
		/// </summary>
		/// <param name="aId">Идентификатор события.</param>
		/// <typeparam name="T">enum</typeparam>
		public void Track<T>(T aId) where T : System.Enum
		{
			var idString = aId.ToString();
			if (idString.Equals("LevelStarted"))
			{
				//TinySauce.OnGameStarted();
			}
			else if (idString.Equals("LevelCompleted"))
			{
				TinySauce.OnGameFinished(true, 0.0f);
			}
			else if (idString.Equals("LevelFailed"))
			{
				TinySauce.OnGameFinished(false, 0.0f);
			}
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
			bool hasLevel = false;
			string levelIndex = string.Empty;
			bool hasScore = false;
			bool? isReplay = null;
			float score = 0.0f;

			for (int i = 0, n = aProperties.Length; i < n; i++)
			{
				if (aProperties[i].name.Equals("level"))
				{
					hasLevel = true;
					levelIndex = aProperties[i].value;
				}
				else if (aProperties[i].name.Equals("score"))
				{
					hasScore = float.TryParse(aProperties[i].value, out score);
				}
                else if (aProperties[i].name.Equals("isReplay"))
                {
                    bool.TryParse(aProperties[i].value, out bool isReplayBool);
                    isReplay = isReplayBool;
                }
			}

			var idString = aId.ToString();
			
			var paramsDict = new Dictionary<string, object>();

			for (int i = 0, n = aProperties.Length; i < n; i++)
			{
				paramsDict.Add(aProperties[i].name, aProperties[i].value);
			}

			// TrackId.LevelStarted
			// --------------------
			if (idString.Equals("LevelStarted"))
			{
				if (hasLevel)
				{
					// If game has levels.
					TinySauce.OnGameStarted(levelIndex);
				}
			}

			// TrackId.LevelCompleted
			// ----------------------
			else if (idString.Equals("LevelCompleted"))
			{
				if (isReplay != null)
                {
                 TinySauce.OnGameFinished(true, score, levelIndex, isReplay.ToString());
                }
                else
                {
                    TinySauce.OnGameFinished(true, score, levelIndex);  
                }
				//if (hasLevel && hasScore)
				//{
				//	// If game has levels and score.
				//	TinySauce.OnGameFinished(true, score, levelIndex);
				//}
				//else if (hasScore && !hasLevel)
				//{
				//	// If game has no levels.
				//	TinySauce.OnGameFinished(score);
				//}
				//else if (!hasScore && hasLevel)
				//{
				//	// If game has no score but have levels.
				//	TinySauce.OnGameFinished(true, 0.0f, levelIndex);
				//}
				//else if (!hasScore && !hasLevel)
				//{
				//	TinySauce.OnGameFinished(true, 0.0f);
				//}
			}

			// TrackId.LevelFailed
			// -------------------
			else if (idString.Equals("LevelFailed"))
			{
                if (isReplay != null)
                {
                    TinySauce.OnGameFinished(true, score, levelIndex, isReplay.ToString());
                }
                else
                {
                    TinySauce.OnGameFinished(true, score, levelIndex);  
                }
				//if (hasScore && hasLevel)
				//{
				//	TinySauce.OnGameFinished(false, score, levelIndex);
				//}
				//else if (hasScore && !hasLevel)
				//{
				//	TinySauce.OnGameFinished(false, score);
				//}
				//else if (!hasScore && hasLevel)
				//{
				//	TinySauce.OnGameFinished(false, 0.0f, levelIndex);
				//}
				//else if (!hasScore && !hasLevel)
				//{
				//	TinySauce.OnGameFinished(false, 0.0f);
				//}
			}
			else
            {
                string designEvent = idString;
                foreach (var keyPair in paramsDict)
                {
                    designEvent += $":{keyPair.Key}_{keyPair.Value}";
                }
				//Debug.Log($"TinySauceAdapter: designEvent = {designEvent}");
				TinySauce.TrackCustomEvent(designEvent);
				//TinySauce.TrackCustomEvent(idString, paramsDict);
			}
		}

        public void OnIAPPurchase(string currencyCode, int amount, string itemType, string itemId, string cartType)
        {
            TinySauce.OnIAPPurchase(currencyCode, amount, itemType, itemId, cartType);
        }

        #endregion
	}
#endif
}