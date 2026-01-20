using System;
using System.Collections;
using DG.Tweening;
using StandaloneHumster;
using UnityConstants;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TopCore
{
    /// <summary>
    ///     Boot v.1.0.0 | 01.01.2023
    ///     Скрипт для показа нескольких лого на страте игры и загрузки основной сцены
    /// </summary>
    public class Boot : MonoBehaviour
    {
        #region Inner Classes

        [Serializable]
        public class LogoSettings
        {
            public bool enabled = true;

            public CanvasGroup canvasGroup;
            public float appearDuration;
            public Ease showEase;
            public float showDuration;
            public float hideDuration;
            public Ease hideEase;
            public bool nextOnStartHide;
            public bool stayShown;
            public bool hideOnSceneLoaded;
        }

        #endregion Inner Classes

        public string nextSceneName;
        public LogoSettings[] logoSettings;
        public ConnectionLostView connectionLostView;
        private int _index;
        private bool _isSceneLoading;
        private void Start()
        {
            _index = -1;
            Prepare();
            ShowNextLogo();
        }

        private void ShowNextLogo()
        {
            _index++;
            if (_index == logoSettings.Length)
            {
                //LoadNextScene();
                StartCoroutine(LoadNextSceneAfterInit());
                return;
            }

            var logo = logoSettings[_index];
            if (!logo.enabled)
            {
                ShowNextLogo();
                return;
            }

            var sequence = DOTween.Sequence();
            sequence.Append(logo.canvasGroup.DOFade(1f, logo.appearDuration).SetEase(logo.showEase));
            if (!logo.stayShown)
            {
                var hideTween = logo.canvasGroup.DOFade(0f, logo.hideDuration).SetDelay(logo.showDuration).SetEase(logo.hideEase);
                if (logo.nextOnStartHide)
                {
                    hideTween.OnStart(ShowNextLogo);
                }

                sequence.Append(hideTween);
            }

            if (!logo.nextOnStartHide || logo.stayShown)
            {
                sequence.OnComplete(ShowNextLogo);
            }
        }

        private void Prepare()
        {
            foreach (var logoSetting in logoSettings)
            {
                logoSetting.canvasGroup.alpha = 0f;
            }
        }

        private IEnumerator LoadNextSceneAfterInit()
        {
            Debug.Log($"TEST_START_TIME: Boot time = {DateTime.Now} START");

            yield return new WaitForEndOfFrame();
            GlobalTime.EventConnectionError += OnConnectionError;
            GlobalTime.Initialize();
            yield return new WaitUntil(() => GlobalTime.isInitialized);
            Debug.Log($"TEST_START_TIME: Boot time = {DateTime.Now} FINISH");

            LoadNextScene();

            void OnConnectionError()
            {
                StopCoroutine(LoadNextSceneAfterInit());
                connectionLostView.SetOnRetry(RetryHandle).Show();
            }

            void RetryHandle()
            {
                GlobalTime.EventConnectionError -= OnConnectionError;
                StartCoroutine(LoadNextSceneAfterInit());
            }
        }
        private void LoadNextScene()
        {
            if (_isSceneLoading)
            {
                return;
            }

            _isSceneLoading = true;
            Debug.Log($"LoadNextScene");
            var operation = SceneManager.LoadSceneAsync(nextSceneName, LoadSceneMode.Additive);
            if (operation != null)
            {
                operation.completed += _ =>
                {
                    var lastLogo = logoSettings.Length == 0 ? null : logoSettings[^1];
                    if (lastLogo != null && lastLogo.hideOnSceneLoaded)
                    {
                        lastLogo.canvasGroup.DOFade(0f, lastLogo.hideDuration).SetUpdate(true).SetDelay(lastLogo.showDuration).SetEase(lastLogo.hideEase).OnComplete(UnloadCurrentScene);
                    }
                    else
                    {
                        UnloadCurrentScene();
                        //StartCoroutine(UnloadCurrentScene());
                    }
                };
            }
        }

        //private IEnumerator UnloadCurrentScene()
        //{
        //    yield return new WaitForSecondsRealtime(1f);
        //    SceneManager.UnloadSceneAsync(Scenes.Boot);
        //}

        private void UnloadCurrentScene()
        {
            SceneManager.UnloadSceneAsync(Scenes.Boot);
        }
    }
}