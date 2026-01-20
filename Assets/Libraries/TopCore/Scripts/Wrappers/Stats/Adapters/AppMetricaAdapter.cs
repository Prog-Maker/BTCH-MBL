namespace TopCore
{
#if APPMETRICA
    using UnityEngine;
    using System.Collections.Generic;
    using Io.AppMetrica;

    public class AppMetricaAdapter : IAdapter, ITracker
    {
       private static string _apiKey = "d1b8794b-7dfe-44fb-812f-e86c878b6ab1";
    #region Private Variables

        private bool _isReady;

    #endregion

    #region IAdapter

        public void Initialize()
        {
            Activate();
            _isReady = true;
        }

        public AdapterId Id => AdapterId.AppMetrica;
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
            AppMetrica.ReportEvent(aId.ToString());
            AppMetrica.SendEventsBuffer();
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

            AppMetrica.ReportEvent(aId.ToString(), JsonUtility.ToJson(dict));
            AppMetrica.SendEventsBuffer();
        }

        public void OnIAPPurchase(string currencyCode, int amount, string itemType, string itemID, string cartType)
        {
            
        }

        #endregion

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Activate()
        {
            AppMetrica.Activate(new AppMetricaConfig(_apiKey)
            {
                FirstActivationAsUpdate = !IsFirstLaunch(),
            });
        }

        private static bool IsFirstLaunch()
        {
            // Implement logic to detect whether the app is opening for the first time.
            // For example, you can check for files (settings, databases, and so on),
            // which the app creates on its first launch.
            return true;
        }
    }
#endif
}