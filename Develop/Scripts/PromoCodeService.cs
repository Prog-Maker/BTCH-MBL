#define TEST_ENABLED
using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using TopCore;
using UnityEngine;

namespace StandaloneHumster
{
    public static class PromoCodeService
    {
        #region Private Constants

#if TEST_ENABLED
        private const string SERVER_URL = "https://api-stage-ninja.gamepromo.io/promo/";
#else
        private const string SERVER_URL = ""https://api.gamepromo.io/promo/";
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

        private static readonly HttpClient _client = new();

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
#if UNITY_WEBGL
            return;
#endif
            bool needSendEvent = !HasSave();
            _retryCount = 0;
            Debug.Log($"PromoCodeService CallClientRegistration: Start LoginClient");
            bool success = await LoginClient();
            Debug.Log($"PromoCodeService CallClientRegistration: Start GetPromoCode");
            string code = await GetPromoCode();
            HamsterDebug.Log($"CallClientRegistration: code = {code}");

            ShowDebugLoginStatus(success);
            Debug.Log($"PromoCodeService CallClientRegistration: Start RegisterEvent");
            await UniTaskEx.Delay(20f);
            if (needSendEvent)
            {
                await RegisterEvent();
            }
        }

        public static async UniTask<bool> RegisterEvent()
        {
            if (!_isRegistered)
            {
                return false;
            }
            await TryReloginClientIfNeeded();


            _eventId = Guid.NewGuid().ToString();

            HamsterDebug.Log($"Starting sending event Generated GUID {_eventId}");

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
                        Debug.LogWarning($"RegisterEvent: TRY RETRY REQUEST _retryCount = {_retryCount}");
                        await UniTaskEx.Delay(RETRY_INTERVAL);
                        _retryCount++;
                        return await RegisterEvent();
                    }

                    return false;
                }
                var jsonEventResponse = JsonConvert.DeserializeObject<JsonEventResponse>(response);

                //HamsterDebug.Log($"event send. Token: {_clientToken}");
                //HamsterDebug.Log(jsonEventResponse.hasCode ? "Promo IS available" : "Promo NOT available");
                HamsterDebug.Log($"RegisterEvent hasCode = {jsonEventResponse.hasCode}  eventsCount = {jsonEventResponse.eventsCount}  eventsTotal = {jsonEventResponse.eventsTotal}");

                hasCode = jsonEventResponse.hasCode;
                _retryCount = 0;
                return jsonEventResponse.hasCode;
            });
      }

        public static async UniTask<string> GetPromoCode()
        {
            if (!_isRegistered)
            {
                return string.Empty;
            }
            lastCode = string.Empty;
            await TryReloginClientIfNeeded();

            return await SendRequestWithReauthorization(async () =>
            {
                var requestData = new
                {
                    promoId = PROMO_ID
                };

                var request = new StringContent(JsonConvert.SerializeObject(requestData), Encoding.UTF8, "application/json");
                string response = await GetResponseFromServer(request, SERVER_URL +PROMO_CODE_URL, true);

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
            
            //HamsterDebug.Log("Appsflyer client id: " + retrievedClientId);

            if (string.IsNullOrEmpty(retrievedClientId))
            {
                Debug.Log($"PromoCodeService LoginClient: Start GetClientIdAsGuid");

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
            Debug.Log($"PromoCodeService LoginClient: Start GetResponseFromServer");
            string response = await GetResponseFromServer(request, SERVER_URL + LOGIN_URL, false);
            if (response == null)
            {
                if (_retryCount < MAX_RETRY_COUNT)
                {
                    Debug.LogWarning($"LoginClient: TRY RETRY REQUEST _retryCount = {_retryCount}");
                    await UniTaskEx.Delay(RETRY_INTERVAL);
                    _retryCount++;
                    return await LoginClient();
                }

                return false;
            }
            HamsterDebug.Log($"LoginClient: Response: {response}");

            var jsonResponse = JsonConvert.DeserializeObject<JsonLoginResponce>(response);
            _clientToken = jsonResponse.clientToken;
            _retryCount = 0;

            if (!string.IsNullOrEmpty(_clientToken))
            {
                HamsterDebug.Log("Token received");

                _isRegistered = true;

                return true;
            }

            _isRegistered = false;
            HamsterDebug.Log("Login failed: _clientToken is empty.");
            return false;
        }

        private static async UniTask<T> SendRequestWithReauthorization<T>(Func<UniTask<T>> requestFunc)
        {
            try
            {
                return await requestFunc();
            }
            catch (HttpRequestException ex)
            {
                _isRegistered = false;

                HamsterDebug.Log("HttpRequestException occurred, attempting to reauthorize. Login will be executed on next event/promo request. Message: " + ex.Message);
                await LoginClient();

                try
                {
                    return await requestFunc();
                }
                catch (Exception retryEx)
                {
                    _isRegistered = false;

                    HamsterDebug.Log($"Request failed after reauthorization. Error: {retryEx.Message}. Login will be executed on next event/promo request");
                    throw;
                }
            }
        }

        private static async UniTask TryReloginClientIfNeeded()
        {
            if (!_isRegistered)
            {
                HamsterDebug.Log("Register Event => User not loggined");
                await LoginClient();
            }
        }

        private static async UniTask<string> GetResponseFromServer(StringContent request, string url, bool isBearerHeader)
        {
            Debug.Log($"PromoCodeService GetResponseFromServer: Start GetHttpResponseMessage");

            var response = await GetHttpResponseMessage(url, request, isBearerHeader);
            if (response == null)
            {
                return null;
            }
            Debug.Log($"PromoCodeService GetResponseFromServer: Start response.Content.ReadAsStringAsync");
            string responseBody = await response.Content.ReadAsStringAsync().AsUniTask();

            return responseBody;
        }

        private static async UniTask<HttpResponseMessage> GetHttpResponseMessage(string url, StringContent jsonRequest, bool isBearerHeader)
        {
            if (isBearerHeader)
            {
                _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _clientToken);
            }

            //Debug.LogWarning($"GetHttpResponseMessage:  url = {url}  jsonRequest = {jsonRequest.ReadAsStringAsync().Result}");
            Debug.Log($"PromoCodeService GetHttpResponseMessage: Start PostAsync");
            var response = await _client.PostAsync(url, jsonRequest).AsUniTask();
            if (!response.IsSuccessStatusCode)
            {
                Debug.LogWarning($"GetHttpResponseMessage: request failed jsonRequest = {jsonRequest.ReadAsStringAsync().Result} url = {url} response.StatusCode = {response.StatusCode} error = {response.Content.ReadAsStringAsync().Result}");
                return null;
            }
            Debug.Log($"PromoCodeService GetHttpResponseMessage: Start EnsureSuccessStatusCode response.StatusCode = {response.StatusCode}");
            response.EnsureSuccessStatusCode();
                
            return response;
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