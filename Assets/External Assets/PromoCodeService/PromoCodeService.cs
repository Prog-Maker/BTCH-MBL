#define TEST_ENABLED
using System;
using System.Text;
using System.Threading.Tasks;
using Newtonsoft.Json;
using TopCore;
using UnityEngine;
using UnityEngine.Networking;
using Cysharp.Threading.Tasks;
using System.Net.Http;

namespace StandaloneHumster
{
    public static class PromoCodeService
    {
        #region Private Constants

#if TEST_ENABLED
        private const string SERVER_URL = "https://api-stage-ninja.gamepromo.io/promo/";
#else
        private const string SERVER_URL = "https://api.gamepromo.io/promo/";
#endif
        private const string LOGIN_URL = "login-client";
        private const string EVENT_URL = "register-event";
        private const string PROMO_CODE_URL = "create-code";

        private const string APP_TOKEN = "112887b0-a8af-4eb2-ac63-d82df78283d9";
        private const string CLIENT_ORIGIN = "deviceid";
        private const string PROMO_ID = "112887b0-a8af-4eb2-ac63-d82df78283d9";
        private const string EVENT_ORIGIN = "undefined";
        private const string GUID_KEY = "hamster_client_id";

        private const float RETRY_INTERVAL = 1f;
        private const float MAX_RETRY_COUNT = 0;
        #endregion Private Constants

        #region Private Variables

        private static string _clientToken;
        private static string _eventId;

        private static bool _isRegistered;
        private static int _retryCount;
        #endregion Private Variables

        #region Getters

        public static bool hasCode { get; private set; }
        public static string lastCode { get; private set; }

        #endregion Getters

        #region Public Methods

        public static async void CallClientRegistration()
        {
            bool needSendEvent = !HasSave();
            _retryCount = 0;
            bool success = await LoginClient();
            string code = await GetPromoCode();
            ShowDebugLoginStatus(success);
            await UniTaskEx.Delay(20f);
            if (needSendEvent)
            {
                await RegisterEvent();
            }
        }

        public static async UniTask<bool> RegisterEvent()
        {
            await TryReloginClientIfNeeded();

            _eventId = Guid.NewGuid().ToString();

            return await SendRequestWithReauthorization(async () =>
            {
                var requestData = new
                {
                    promoId = PROMO_ID,
                    eventId = _eventId,
                    eventOrigin = EVENT_ORIGIN
                };

                var request = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
                string response = await GetResponseFromServer(request, SERVER_URL + EVENT_URL, true);
                if (response == null)
                {
                    if (_retryCount < MAX_RETRY_COUNT)
                    {
                        await UniTask.Delay(TimeSpan.FromSeconds(RETRY_INTERVAL));
                        _retryCount++;
                        return await RegisterEvent();
                    }

                    return false;
                }
                var jsonEventResponse = JsonConvert.DeserializeObject<JsonEventResponse>(response);
                hasCode = jsonEventResponse.hasCode;
                _retryCount = 0;
                HamsterDebug.Log($"RegisterEvent hasCode = {jsonEventResponse.hasCode}  eventsCount = {jsonEventResponse.eventsCount}  eventsTotal = {jsonEventResponse.eventsTotal}");
                return jsonEventResponse.hasCode;
            });
        }

        public static async UniTask<string> GetPromoCode()
        {
            lastCode = string.Empty;
            await TryReloginClientIfNeeded();

            return await SendRequestWithReauthorization(async () =>
            {
                var requestData = new
                {
                    promoId = PROMO_ID
                };

                var request = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
                string response = await GetResponseFromServer(request, SERVER_URL + PROMO_CODE_URL, true);

                if (response == null)
                {
                    return string.Empty;
                }

                var jsonResponse = JsonConvert.DeserializeObject<JsonPromoCodeResponse>(response);

                hasCode = !string.IsNullOrEmpty(jsonResponse?.promoCode);
                ShowDebugPromoStatus(jsonResponse);
                _retryCount = 0;
                if (!hasCode)
                {
                    return string.Empty;
                }

                lastCode = jsonResponse?.promoCode;
                return lastCode;
            });
        }

        #endregion Public Methods

        #region Private Methods

        private static async UniTask<bool> LoginClient()
        {
            if (_isRegistered)
            {
                return true;
            }

            string retrievedClientId = string.Empty; // AppsFlyer.getAppsFlyerId();
            if (string.IsNullOrEmpty(retrievedClientId))
            {
                retrievedClientId = GetClientIdAsGuid();

                HamsterDebug.Log($"Client id: {retrievedClientId}");
            }

            var requestData = new
            {
                appToken = APP_TOKEN,
                clientId = retrievedClientId,
                clientOrigin = CLIENT_ORIGIN
            };

            var request = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
            string response = await GetResponseFromServer(request, SERVER_URL + LOGIN_URL, false);
            if (response == null)
            {
                if (_retryCount < MAX_RETRY_COUNT)
                {
                    await UniTask.Delay(TimeSpan.FromSeconds(RETRY_INTERVAL));
                    _retryCount++;
                    return await LoginClient();
                }

                return false;
            }
            var jsonResponse = JsonConvert.DeserializeObject<JsonLoginResponce>(response);
            _clientToken = jsonResponse.clientToken;
            _retryCount = 0;
            HamsterDebug.Log($"LoginClient: Response: {response}");

            if (!string.IsNullOrEmpty(_clientToken))
            {
                _isRegistered = true;
                return true;
            }

            _isRegistered = false;
            return false;
        }

        private static async UniTask<T> SendRequestWithReauthorization<T>(Func<UniTask<T>> requestFunc)
        {
            try
            {
                return await requestFunc();
            }
            catch (Exception)
            {
                _isRegistered = false;
                await LoginClient();

                try
                {
                    return await requestFunc();
                }
                catch (Exception)
                {
                    _isRegistered = false;
                    throw;
                }
            }
        }

        private static async UniTask TryReloginClientIfNeeded()
        {
            if (!_isRegistered)
            {
                await LoginClient();
            }
        }

        private static async UniTask<string> GetResponseFromServer(StringContent request, string url, bool isBearerHeader)
        {
            UnityWebRequest response = await GetHttpResponseMessage(url, request, isBearerHeader);
            if (response == null)
            {
                return null;
            }
            return response.downloadHandler.text;
        }

        private static async UniTask<UnityWebRequest> GetHttpResponseMessage(string url, StringContent jsonRequest, bool isBearerHeader)
        {
            UnityWebRequest request = new UnityWebRequest(url, "POST");
            byte[] bodyRaw = Encoding.UTF8.GetBytes(jsonRequest.ReadAsStringAsync().Result);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            if (isBearerHeader)
            {
                request.SetRequestHeader("Authorization", "Bearer " + _clientToken);
            }

            await request.SendWebRequest();

            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"GetHttpResponseMessage: request failed url = {url}, response code = {request.responseCode}, error = {request.error}");
                return null;
            }

            return request;
        }

        private static string GetClientIdAsGuid()
        {
            if (!HasSave())
            {
                PlayerPrefs.SetString(GUID_KEY, Guid.NewGuid().ToString());
            }

            return PlayerPrefs.GetString(GUID_KEY);
        }

        private static bool HasSave()
        {
            return PlayerPrefs.HasKey(GUID_KEY);
        }


        private static void ShowDebugPromoStatus(JsonPromoCodeResponse jsonResponse)
        {
            if (hasCode)
            {
                HamsterDebug.Log($"Receiving Promo code: { jsonResponse.promoCode} eventsCount = {jsonResponse.eventsCount} eventsTotal = {jsonResponse.eventsTotal}");
            }
            else
            {
                HamsterDebug.Log($"No Code eventsCount = {jsonResponse.eventsCount} eventsTotal = {jsonResponse.eventsTotal}");
            }
        }

        private static void ShowDebugLoginStatus(bool success)
        {
            if (success)
            {
                HamsterDebug.Log("Client login succeeded. Token: " + _clientToken);
            }
            else
            {
                HamsterDebug.Log("Client login failed.");
            }
        }
        #endregion Private Methods
    }
}
