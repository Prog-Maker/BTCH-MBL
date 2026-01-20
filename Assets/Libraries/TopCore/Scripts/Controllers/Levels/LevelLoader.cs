// ReSharper disable UnusedMember.Global

using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TopCore
{
    /// <summary>
    ///     LevelLoader v.1.0.0 | 01.01.2022
    ///     Простой манагер для управления загрузкой сцен в игре
    /// </summary>
    public class LevelLoader : MonoBehaviour
    {
        public delegate void LevelLoaderCallback();

        public delegate void LevelLoaderDelegate(string aSceneName, float aProgress);

        /// <summary>
        ///     Событие возникающее когда начинается процесс загрузки уровня.
        /// </summary>
        public event LevelLoaderDelegate EventBeginLoading;

        /// <summary>
        ///     Событие возникающее во время процесса уровня.
        /// </summary>
        public event LevelLoaderDelegate EventProcessLoading;

        /// <summary>
        ///     Событие возникающе когда процесс загрузки уровня завершен.
        /// </summary>
        public event LevelLoaderDelegate EventFinishLoading;

        /// <summary>
        ///     Событие возникающее когда начинается процесс выгрузки уровня.
        /// </summary>
        public event LevelLoaderDelegate EventBeginUnloading;

        /// <summary>
        ///     Событие возникающее во время процесса выгрузки уровня.
        /// </summary>
        public event LevelLoaderDelegate EventProcessUnloading;

        /// <summary>
        ///     Событие возникающее когда процесс выгрузки уровня завершен.
        /// </summary>
        public event LevelLoaderDelegate EventFinishUnloading;

        [Header("Loading Settings")]
        public ThreadPriority loadThreadPriority;
        public float delayAfterSceneLoading = 0.25f;

        [HideInInspector]
        public List<string> scenesHistory = new();

        #region Private Variables

        private AsyncOperation _operation = new();
        private readonly Stopwatch _stopwatch = new();
        private string _nextScene;
        private float _progress;

        private LevelLoaderCallback _beginLoadingCallback;
        private LevelLoaderCallback _finishLoadingCallback;
        private LevelLoaderCallback _beginUnloadingCallback;
        private LevelLoaderCallback _finishUnloadingCallback;

        #endregion Private Variables

        #region Getters / Setters

        /// <summary>
        ///     Определяет имя текущей загруженной сцены.
        /// </summary>
        public string currentScene { get; private set; }

        /// <summary>
        ///     Определяет загружена ли в данный момент времени какая-либо сцена.
        /// </summary>
        public bool hasScene { get; private set; }

        #endregion Getters / Setters

        #region Public Methods

        /// <summary>
        ///     Выгружает последнюю загруженную сцену и загружает новую.
        /// </summary>
        /// <param name="aSceneName">Имя сцены которую нужно загрузить после выгрузки текущей.</param>
        public LevelLoader UnloadCurrentAndLoad(string aSceneName)
        {
            _nextScene = aSceneName;
            EventFinishUnloading += UnloadedHandler;
            UnloadScene(currentScene);
            return this;
        }

        /// <summary>
        ///     Загружает новую сцену по имени.
        /// </summary>
        /// <param name="aSceneName">Имя сцены которую нужно загрузить.</param>
        public LevelLoader LoadScene(string aSceneName)
        {
            StartCoroutine(AsyncLoading(aSceneName));
            return this;
        }

        /// <summary>
        ///     Выгружает сцену по имени.
        /// </summary>
        /// <param name="aSceneName">Имя сцены которую нужно выгрузить.</param>
        public LevelLoader UnloadScene(string aSceneName)
        {
            StartCoroutine(AsyncUnloading(aSceneName));
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый обратный вызов на начало загрузки сцены.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        public LevelLoader OnBeginLoading(LevelLoaderCallback aCallback)
        {
            _beginLoadingCallback = aCallback;
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый обратный вызов на завершение загрузки сцены.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        public LevelLoader OnFinishLoading(LevelLoaderCallback aCallback)
        {
            _finishLoadingCallback = aCallback;
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый обратный вызов на начало выгрузки сцены.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        public LevelLoader OnBeginUnloading(LevelLoaderCallback aCallback)
        {
            _beginUnloadingCallback = aCallback;
            return this;
        }

        /// <summary>
        ///     Устанавливает одноразовый обратный вызов на завершение выгрузки сцены.
        /// </summary>
        /// <param name="aCallback">Обратный вызов.</param>
        public LevelLoader OnFinishUnloading(LevelLoaderCallback aCallback)
        {
            _beginUnloadingCallback = aCallback;
            return this;
        }

        #endregion Public Methods

        #region Private Methods

        private void AddToHistory(string aSceneName)
        {
            scenesHistory.Add(aSceneName);
            if (scenesHistory.Count > 10)
            {
                scenesHistory.PopFirst();
            }
        }

        private IEnumerator AsyncLoading(string aSceneName)
        {
            ADebug.Verbose($"Start loading `{aSceneName}` scene.", "[LevelLoader]");

            _stopwatch.Reset();
            _stopwatch.Start();

            _progress = 0.0f;

            _beginLoadingCallback?.Invoke();
            _beginLoadingCallback = null;
            EventBeginLoading?.Invoke(aSceneName, _progress);

            Application.backgroundLoadingPriority = loadThreadPriority;
            _operation = SceneManager.LoadSceneAsync(aSceneName, LoadSceneMode.Additive);
            _operation.allowSceneActivation = false;

            while (!_operation.isDone)
            {
                if (!Mathf.Approximately(_operation.progress, _progress))
                {
                    _progress = _operation.progress;
                    EventProcessLoading?.Invoke(aSceneName, _progress);
                }

                // Check if the load has finished
                if (_operation.progress >= 0.9f)
                {
                    _operation.allowSceneActivation = true;
                }

                yield return null;
            }

            yield return new WaitForSeconds(delayAfterSceneLoading);

            _progress = 1.0f;
            EventProcessLoading?.Invoke(aSceneName, _progress);

            currentScene = aSceneName;
            hasScene = true;

            AddToHistory(aSceneName);
            _stopwatch.Stop();
            ADebug.Verbose($"Scene `{aSceneName}` loaded in {_stopwatch.Elapsed.TotalMilliseconds} ms.", "[LevelLoader]");

            EventFinishLoading?.Invoke(currentScene, _progress);
            _finishLoadingCallback?.Invoke();
            _finishLoadingCallback = null;
        }

        private IEnumerator AsyncUnloading(string aSceneName)
        {
            ADebug.Verbose($"Start unloading `{aSceneName}` scene.", "[LevelLoader]");

            _stopwatch.Reset();
            _stopwatch.Start();

            yield return new WaitForSeconds(0.1f);

            _progress = 0.0f;
            _beginUnloadingCallback?.Invoke();
            _beginUnloadingCallback = null;
            EventBeginUnloading?.Invoke(aSceneName, _progress);

            Application.backgroundLoadingPriority = loadThreadPriority;

            _operation = SceneManager.UnloadSceneAsync(aSceneName, UnloadSceneOptions.UnloadAllEmbeddedSceneObjects);
            _operation.allowSceneActivation = false;

            while (!_operation.isDone)
            {
                if (!Mathf.Approximately(_operation.progress, _progress))
                {
                    _progress = _operation.progress;
                    EventProcessUnloading?.Invoke(aSceneName, _progress);
                }

                if (_operation.progress >= 0.9f)
                {
                    _operation.allowSceneActivation = true;
                }

                yield return null;
            }

            _progress = 1.0f;
            EventProcessUnloading?.Invoke(aSceneName, _progress);

            hasScene = false;
            currentScene = string.Empty;

            _stopwatch.Stop();
            ADebug.Verbose($"Scene `{aSceneName}` unloaded in {_stopwatch.Elapsed.TotalMilliseconds}ms.", "[LevelLoader]");

            EventFinishUnloading?.Invoke(scenesHistory[^1], _progress);
            _finishUnloadingCallback?.Invoke();
            _finishUnloadingCallback = null;
        }

        #endregion Private Methods

        #region Event Handlers

        private void UnloadedHandler(string aSceneName, float aProgress)
        {
            EventFinishUnloading -= UnloadedHandler;
            LoadScene(_nextScene);
        }

        #endregion Event Handlers
    }
}