using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;

#if !UNITY_WEBGL
using System.IO;
using System.Net;
#endif

namespace TopCore
{
    [DefaultExecutionOrder(-10999)]
    public class GlobalTime : MonoBehaviour
    {
        #region Inner Classes

        [Serializable]
        public class TimeZoneResponse
        {
            public string dateTime;
            public string timeZone; // В случае необходимости, можно использовать это поле для обработки информации о часовом поясе
        }

        #endregion Inner Classes

        private const int MAX_ERRORS_COUNT = 3;
        private const string API_URL = "https://timeapi.io/api/Time/current/zone?timeZone=UTC";
        private const float UPDATE_INTERVAL = 1f;

        public static event Action EventConnectionError;

        public int cheatDayOffset;
        public int requestTimeout = 5;

        public static DateTime now => _instance.GetCurrentTime();
        public static bool isInitialized { get; private set; }

        private static GlobalTime _instance;
        private DateTime _currentDateTime = DateTime.UtcNow;
        private float _lastUpdateTime;
        private int _errorsCount;

        private void Awake()
        {
            _instance = this;
            _lastUpdateTime = Time.realtimeSinceStartup;
        }

        public static void Initialize()
        {
            _instance.InitializeInner();
        }

        public void InitializeInner()
        {
            _errorsCount = 0;
#if UNITY_WEBGL
            StartCoroutine(GetUtcTimeCoroutine());
#else
            GetUtcTimeFromApi();
#endif
        }

        private DateTime ParseDateTime(string timeData)
        {
            var timeResponse = JsonUtility.FromJson<TimeZoneResponse>(timeData);
            if (DateTime.TryParse(timeResponse.dateTime, out var utcDateTime))
            {
                return utcDateTime;
            }

            throw new Exception("Failed to parse UTC DateTime string.");
        }

        private DateTime GetCurrentTime()
        {
            var delta = TimeSpan.FromSeconds(Time.realtimeSinceStartup - _lastUpdateTime);
            //Debug.Log($"GetCurrentTime: delta = {delta} _lastUpdateTime = {_lastUpdateTime} Time.realtimeSinceStartup = {Time.realtimeSinceStartup} DateTime.UtcNow = {DateTime.UtcNow}");
            //#if UNITY_EDITOR
            if (cheatDayOffset != 0)
            {
                return _currentDateTime + delta + TimeSpan.FromDays(cheatDayOffset);
            }

            //#endif
            return _currentDateTime + delta;
        }

#if !UNITY_WEBGL
        private void GetUtcTimeFromApi()
        {
            // Создаем запрос к API timeapi.io
            var request = (HttpWebRequest)WebRequest.Create(API_URL);
            request.Timeout = requestTimeout;

            // Отправляем запрос и получаем ответ
            try
            {
                using var response = request.GetResponse();
                using var stream = response.GetResponseStream();
                if (stream != null)
                {
                    using var reader = new StreamReader(stream);
                    string jsonResponse = reader.ReadToEnd();
                    var dateTime = ParseDateTime(jsonResponse);
                    if (dateTime == DateTime.MinValue)
                    {
                        RestartRequest();
                    }
                    else
                    {
                        _currentDateTime = dateTime;
                        _lastUpdateTime = Time.realtimeSinceStartup;
                        isInitialized = true;
                        return;
                    }
                }
            }
            catch
            {
                RestartRequest();
                return;
            }

            RestartRequest();
        }
#endif

        private IEnumerator GetUtcTimeCoroutine()
        {
            Debug.Log($"GetUtcTimeCoroutine:");
            var request = UnityWebRequest.Get(API_URL);
            request.timeout = requestTimeout / 1000; // UnityWebRequest timeout принимает значение в секундах

            // Отправляем запрос и ждем ответа
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.ConnectionError || request.result == UnityWebRequest.Result.ProtocolError)
            {
                RestartRequest();
            }
            else
            {
                // Получаем JSON-ответ
                string jsonResponse = request.downloadHandler.text;
                Debug.Log($"GetUtcTimeCoroutine: jsonResponse = {jsonResponse}");
                var dateTime = ParseDateTime(jsonResponse);
                if (dateTime == DateTime.MinValue)
                {
                    RestartRequest();
                }
                else
                {
                    _currentDateTime = dateTime;
                    _lastUpdateTime = Time.realtimeSinceStartup;
                    isInitialized = true;
                }
            }
        }

        private IEnumerator UpdateTimeAfterDelay()
        {
            yield return new WaitForSeconds(UPDATE_INTERVAL);
#if UNITY_WEBGL
            StartCoroutine(GetUtcTimeCoroutine());
#else
            GetUtcTimeFromApi();
#endif
        }

        private void RestartRequest()
        {
            _errorsCount++;
            if (_errorsCount >= MAX_ERRORS_COUNT)
            {
                EventConnectionError?.Invoke();
                _errorsCount = 0;
                return;
            }

            StartCoroutine(UpdateTimeAfterDelay());
        }
    }
}