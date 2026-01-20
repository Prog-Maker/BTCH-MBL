using System;
using UnityEngine;

namespace TopCore
{
    public class NetworkCheckingComponent : MonoBehaviour
    {
        private const string CONNECTION_URL_STR = "www.google.com";
        private const string CONNECTION_URL_STR_ALT = "www.bing.com";

        private readonly Network _network = new();

        public async void CheckInternet(Action<bool> callback)
        {
#if UNITY_WEBGL
            callback?.Invoke(true);
            return;
#endif
            Network.networkType = Network.NetworkTypeEnum.Undefined;

            string checkUrl = CONNECTION_URL_STR;
            string value = await _network.SimpleStringRequest(checkUrl, null, 10);
            InternetTypeDetection(value, true);

            if (_network.internetAvailable)
            {
                callback?.Invoke(true);
                return;
            }

            Network.networkType = Network.NetworkTypeEnum.Undefined;

            checkUrl = CONNECTION_URL_STR_ALT;
            value = await _network.SimpleStringRequest(checkUrl, null, 10);
            InternetTypeDetection(value, true);

            callback?.Invoke(_network.internetAvailable);
        }

        private void InternetTypeDetection(string requestValue, bool setUndefinedIfNone = false)
        {
            if (!string.IsNullOrEmpty(requestValue))
            {
                switch (Application.internetReachability)
                {
                    case NetworkReachability.ReachableViaLocalAreaNetwork:
                    {
                        Network.networkType = Network.NetworkTypeEnum.WiFi;
                    }
                        break;

                    case NetworkReachability.ReachableViaCarrierDataNetwork:
                    {
                        Network.networkType = Network.NetworkTypeEnum.Mobile;
                    }
                        break;

                    case NetworkReachability.NotReachable:
                    {
                        Network.networkType = setUndefinedIfNone ? Network.NetworkTypeEnum.Undefined : Network.NetworkTypeEnum.None;
                    }
                        break;
                }
            }
            else
            {
                Network.networkType = Network.NetworkTypeEnum.None;
            }
        }
    }
}