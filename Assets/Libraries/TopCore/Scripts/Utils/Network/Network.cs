// ReSharper disable UnusedMember.Global

using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

namespace TopCore
{
    /// <summary>
    ///     Network v.1.0.0 | 01.01.2023
    ///     Класс для работы с сетью
    /// </summary>
    public class Network
    {
        public enum NetworkTypeEnum
        {
            Undefined,
            None,
            Mobile,
            WiFi,
        }

        public static NetworkTypeEnum networkType = NetworkTypeEnum.Undefined;
        public bool internetAvailable => networkType != NetworkTypeEnum.None;

        private readonly List<CancellationTokenSource> _taskTokens = new();

        public async Task<string> SimpleStringRequest(string url, Action<float> progress, int timeout = 0)
        {
            if (!CheckInternetAvailable())
            {
                return null;
            }

            using var response = await WebRequestBuffer(url, progress, timeout);
            if (response == null)
            {
                Debug.LogWarning("[Network]: error request [response is null]");

                return null;
            }

            if (response.result != UnityWebRequest.Result.ProtocolError && response.result != UnityWebRequest.Result.ConnectionError)
            {
                return response.downloadHandler.text;
            }

            Debug.LogErrorFormat("[Network]: error request [{0}, {1}]", url, response.error);

            return null;
        }

        public async Task<byte[]> SimpleByteRequest(string url, Action<float> progress, int timeout = 0)
        {
            if (!CheckInternetAvailable())
            {
                return null;
            }

            using var response = await WebRequestBuffer(url, progress, timeout);
            if (response == null)
            {
                Debug.LogWarning("[Network]: error request [response is null]");

                return null;
            }

            if (response.result != UnityWebRequest.Result.ProtocolError && response.result != UnityWebRequest.Result.ConnectionError)
            {
                return response.downloadHandler.data;
            }

            Debug.LogErrorFormat("[Network]: error request [{0}, {1}]", url, response.error);

            return null;
        }

        public async Task<AudioClip> Request(string url, AudioType audioType, Action<float> progress, int timeout = 0)
        {
            if (!CheckInternetAvailable())
            {
                return null;
            }

            using var response = await WebRequestAudio(url, audioType, progress, timeout);
            if (response == null)
            {
                Debug.LogWarning("[Network]: error request [response is null]");

                return null;
            }

            if (response.result != UnityWebRequest.Result.ProtocolError && response.result != UnityWebRequest.Result.ConnectionError)
            {
                return DownloadHandlerAudioClip.GetContent(response);
            }

            Debug.LogErrorFormat("[Network]: error request [{0}, {1}]", url, response.error);

            return null;
        }

        public async Task<string> Request(string url, Dictionary<string, string> param, Action<float> progress, int timeout = 0)
        {
            if (!CheckInternetAvailable())
            {
                return null;
            }

            using var response = await WebRequestPost(url, param, progress, timeout);
            if (response == null)
            {
                Debug.LogWarning("[Network]: error request [response is null]");

                return null;
            }

            if (response.result != UnityWebRequest.Result.ProtocolError && response.result != UnityWebRequest.Result.ConnectionError)
            {
                return response.downloadHandler.text;
            }

            Debug.LogErrorFormat("[Network]: error request [{0}, {1}]", url, response.error);

            return null;
        }

        public async Task<Texture2D> Request(string url, Action<float> progress, int timeout = 0)
        {
            if (!CheckInternetAvailable())
            {
                return null;
            }

            using var response = await WebRequestTexture(url, progress, timeout);
            if (response == null)
            {
                Debug.LogWarning("[Network]: error request [response is null]");

                return null;
            }

            if (response.result != UnityWebRequest.Result.ProtocolError && response.result != UnityWebRequest.Result.ConnectionError)
            {
                return DownloadHandlerTexture.GetContent(response);
            }

            Debug.LogErrorFormat("[Network]: error request [{0}, {1}]", url, response.error);

            return null;
        }

        public async Task<string> Request(string url, string data, Action<float> progress, int timeout = 0)
        {
            if (!CheckInternetAvailable())
            {
                return null;
            }

            using var response = await WebRequestPost(url, data, progress, timeout);
            if (response == null)
            {
                Debug.LogWarning("[Network]: error request [response is null]");

                return null;
            }

            if (response.result != UnityWebRequest.Result.ProtocolError && response.result != UnityWebRequest.Result.ConnectionError)
            {
                return response.downloadHandler.text;
            }

            Debug.LogErrorFormat("[Network]: error request [{0}, {1}]", url, response.error);

            return null;
        }

        public async Task<int> Request(string url, int timeout = 0)
        {
            if (!CheckInternetAvailable())
            {
                return -1;
            }

            var request = UnityWebRequest.Head(url);
            request.timeout = timeout;

            var cancellationToken = new CancellationTokenSource();
            _taskTokens.Add(cancellationToken);

            using var response = await WebRequest(cancellationToken, request, null);
            if (response == null)
            {
                Debug.LogWarning("[Network]: error request [response is null]");

                return -1;
            }

            if (response.result != UnityWebRequest.Result.ProtocolError && response.result != UnityWebRequest.Result.ConnectionError)
            {
                string contentLength = response.GetResponseHeader("Content-Length");

                if (int.TryParse(contentLength, out int returnValue))
                {
                    return returnValue;
                }

                return -1;
            }

            Debug.LogErrorFormat("[Network]: error request [{0}, {1}]", url, response.error);

            return -1;
        }

        public async Task<AssetBundle> Request(string url, Hash128 hash, Action<float> progress, int timeout = 0)
        {
            if (!CheckInternetAvailable())
            {
                return null;
            }

            var request = hash == default ? WebRequestBundle(url, progress, timeout) : WebRequestBundle(url, hash, progress, timeout);

            using var response = await request;
            if (response == null)
            {
                Debug.LogWarning("[Network]: error request [response is null]");

                return null;
            }

            if (response.result != UnityWebRequest.Result.ProtocolError && response.result != UnityWebRequest.Result.ConnectionError)
            {
                return DownloadHandlerAssetBundle.GetContent(response);
            }

            Debug.LogErrorFormat("[Network]: error request [{0}, {1}]", url, response.error);

            return null;
        }

        public void Clear()
        {
            foreach (var token in _taskTokens)
            {
                token.Cancel();
            }

            _taskTokens.Clear();
        }

        private bool CheckInternetAvailable()
        {
            if (!internetAvailable)
            {
                Debug.LogAssertion("[Network]: no internet connection");

                return false;
            }

            return true;
        }

        private async Task<UnityWebRequest> WebRequestPost(string url, Dictionary<string, string> formFields, Action<float> progress, int timeout)
        {
            var request = UnityWebRequest.Post(url, formFields);
            //request.certificateHandler = new CertificateWhore(); //Gemini
            request.timeout = timeout;

            var cancellationToken = new CancellationTokenSource();
            _taskTokens.Add(cancellationToken);

            return await WebRequest(cancellationToken, request, progress);
        }

        private async Task<UnityWebRequest> WebRequestPost(string url, string data, Action<float> progress, int timeout)
        {
            var request = new UnityWebRequest(url, UnityWebRequest.kHttpVerbPOST)
            {
                uploadHandler = new UploadHandlerRaw(Encoding.UTF8.GetBytes(data)),
                downloadHandler = new DownloadHandlerBuffer()
            };

            request.uploadHandler.contentType = "application/json";
            request.timeout = timeout;

            var cancellationToken = new CancellationTokenSource();
            _taskTokens.Add(cancellationToken);

            return await WebRequest(cancellationToken, request, progress);
        }

        private async Task<UnityWebRequest> WebRequestBuffer(string url, Action<float> progress, int timeout)
        {
            var request = UnityWebRequest.Get(url);
            request.timeout = timeout;

            var cancellationToken = new CancellationTokenSource();
            _taskTokens.Add(cancellationToken);

            return await WebRequest(cancellationToken, request, progress);
        }

        private async Task<UnityWebRequest> WebRequestTexture(string url, Action<float> progress, int timeout)
        {
            var request = UnityWebRequestTexture.GetTexture(url);
            request.timeout = timeout;

            var cancellationToken = new CancellationTokenSource();
            _taskTokens.Add(cancellationToken);

            return await WebRequest(cancellationToken, request, progress);
        }

        private async Task<UnityWebRequest> WebRequestAudio(string url, AudioType audioType, Action<float> progress, int timeout)
        {
            var request = UnityWebRequestMultimedia.GetAudioClip(url, audioType);
            request.timeout = timeout;

            var cancellationToken = new CancellationTokenSource();
            _taskTokens.Add(cancellationToken);

            return await WebRequest(cancellationToken, request, progress);
        }

        private async Task<UnityWebRequest> WebRequestBundle(string url, Hash128 hash, Action<float> progress, int timeout)
        {
            var request = UnityWebRequestAssetBundle.GetAssetBundle(url, hash);
            request.timeout = timeout;
            var cancellationToken = new CancellationTokenSource();
            _taskTokens.Add(cancellationToken);

            return await WebRequest(cancellationToken, request, progress);
        }

        private async Task<UnityWebRequest> WebRequestBundle(string url, Action<float> progress, int timeout)
        {
            var request = UnityWebRequestAssetBundle.GetAssetBundle(url);
            request.timeout = timeout;

            var cancellationToken = new CancellationTokenSource();
            _taskTokens.Add(cancellationToken);

            return await WebRequest(cancellationToken, request, progress);
        }

        private async Task<UnityWebRequest> WebRequest(CancellationTokenSource cancellationToken, UnityWebRequest request, Action<float> progress)
        {
#if !UNITY_WEBGL
            while (!Caching.ready)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    Debug.Log("[Network]: cancel request");

                    return null;
                }

                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            }
#endif

#pragma warning disable CS4014
            request.SendWebRequest();
#pragma warning restore CS4014

            while (!request.isDone)
            {
                if (cancellationToken.IsCancellationRequested)
                {
                    Debug.Log("[Network]: cancel request");

                    request.Abort();
                    request.Dispose();

                    return null;
                }

                progress?.Invoke(request.downloadProgress);

                await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate);
            }

            if (_taskTokens.Contains(cancellationToken))
            {
                _taskTokens.Remove(cancellationToken);
            }

            progress?.Invoke(1f);

            return request;
        }
    }
}