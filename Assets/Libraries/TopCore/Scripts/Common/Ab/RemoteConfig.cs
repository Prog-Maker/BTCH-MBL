using System;
using System.Collections.Generic;
using UnityEngine;

namespace TopCore
{
#if GAMEANALYTICS
    using GameAnalyticsSDK;

#endif
    /// <summary>
    /// RemoteConfig v.1.0.1 | 18.01.2024
    /// Класс для работы с АБ тестами и ремот конфигами из GameAnalystics
    /// </summary>
    [AddComponentMenu("TopCore/Remote Config")]
    public class RemoteConfig : MonoBehaviour
    {
        public enum Kind
        {
            None = 0,
            AbTest = 1,
            Config = 2
        }

        [Serializable]
        public struct DecisionItem
        {
            public string key;
            public Decision decision;
        }

        [Serializable]
        public struct ConfigItem
        {
            public Kind kind;
            public string name;
            public string defaultValue;
            public string comment;
            public bool isEditComment;
            public bool isOpened;
            public DecisionItem[] decisions;
        }

        #region Public Variables

        [HideInInspector]
        public ConfigItem[] configs = Array.Empty<ConfigItem>();

        public delegate void RemoteConfigDelegate();
        public event RemoteConfigDelegate EventConfigUpdate;

        #endregion Public Variables

        #region Private Variables

        private RemoteConfigDelegate _configUpdateCallback;

        private static readonly Dictionary<string, string> DEBUG_KEYS = new();
        private static RemoteConfig instanceInner;

        #endregion Private Variables

        #region Getters / Setters

        public static bool isInitialized => instance != null;

        public static RemoteConfig instance
        {
            get
            {
                ADebug.Assert(instanceInner == null, "Not initialized yet!", "[RemoteConfig]");
                return instanceInner;
            }
        }

        #endregion Getters / Setters

        #region Unity Calls

        private void Awake()
        {
            instanceInner = this;
            ADebug.Verbose("Initialized.", "[RemoteConfig]");

#if GAMEANALYTICS
            GameAnalytics.OnRemoteConfigsUpdatedEvent += RemoteConfigUpdatedHandler;
#endif
        }

        private void OnDestroy()
        {
#if GAMEANALYTICS
            GameAnalytics.OnRemoteConfigsUpdatedEvent -= RemoteConfigUpdatedHandler;
#endif
        }

        #endregion Unity Calls

        #region Public Methods

        public static void OnConfigUpdate(RemoteConfigDelegate aCallback)
        {
            if (!isInitialized)
            {
                return;
            }

            instanceInner._configUpdateCallback = aCallback;
        }

        /// <summary>
        ///     Устанавливает тестовый ключ для отладки А/Б теста из кода.
        /// </summary>
        /// <param name="aConfigId">Идентификатор теста.</param>
        /// <param name="aValue">Значение теста.</param>
        /// <typeparam name="T">Enum</typeparam>
        public static void SetDebugKey<T>(T aConfigId, string aValue) where T : Enum
        {
            if (DEBUG_KEYS.ContainsKey(aConfigId.ToString()))
            {
                DEBUG_KEYS[aConfigId.ToString()] = aValue;
            }
            else
            {
                DEBUG_KEYS.Add(aConfigId.ToString(), aValue);
            }

            ADebug.Verbose($"Set debug key `{aValue}` for `{aConfigId}` test.", "[RemoteConfig]");
        }

        /// <summary>
        ///     Возвращает текущий ключ для указанного А/Б теста.
        /// </summary>
        /// <param name="aConfigId">Идентификатор конфига.</param>
        /// <typeparam name="T">Enum</typeparam>
        /// <returns>Извлеченное значение.</returns>
        public static string GetKey<T>(T aConfigId) where T : Enum
        {
            var currentTest = GetConfigItem(aConfigId);
            string decisionKey = currentTest.defaultValue;

#if GAMEANALYTICS
            if (GameAnalytics.IsRemoteConfigsReady())
            {
                decisionKey = GameAnalytics.GetRemoteConfigsValueAsString(
                    aConfigId.ToString(),
                    currentTest.defaultValue
                );
            }
#endif
            return DEBUG_KEYS.ContainsKey(aConfigId.ToString())
                       ? DEBUG_KEYS[aConfigId.ToString()]
                       : decisionKey;
        }

        /// <summary>
        ///     Извлекает значение конфига по его индентификатору.
        /// </summary>
        /// <param name="aConfigId">Идентификатор конфига.</param>
        /// <typeparam name="T">Enum</typeparam>
        /// <returns>Извлеченное значение.</returns>
        public static string GetConfig<T>(T aConfigId) where T : Enum
        {
            var config = GetConfigItem(aConfigId);
            if (config.kind != Kind.Config)
            {
                ADebug.Warning($"Requesting `{aConfigId.ToString()}` as config value but it's a `{config.kind}` value.", "[RemoteConfig]");
            }

            string result = config.defaultValue;

#if GAMEANALYTICS
            if (GameAnalytics.IsRemoteConfigsReady())
            {
                return GameAnalytics.GetRemoteConfigsValueAsString(
                    aConfigId.ToString(),
                    result
                );
            }
#endif
            return DEBUG_KEYS.ContainsKey(aConfigId.ToString())
                       ? DEBUG_KEYS[aConfigId.ToString()]
                       : result;
        }

        /// <summary>
        ///     Извлекает список числовых значений. Список дефолтных значений
        ///     должен соотвествовать по длине списку значений с сервера.
        /// </summary>
        /// <param name="aConfigId">Идентификатор конфига.</param>
        /// <param name="aSeparator">Разделитель.</param>
        /// <param name="aResult">Дефолтные значения.</param>
        /// <typeparam name="T">Enum</typeparam>
        public static void GetConfig<T>(T aConfigId, char aSeparator, ref string[] aResult) where T : Enum
        {
            var arr = GetConfig(aConfigId).Split(aSeparator);
            if (arr.Length == aResult.Length)
            {
                for (int i = 0, n = aResult.Length; i < n; i++)
                {
                    aResult[i] = arr[i];
                }
            }
            else
            {
                ADebug.Warning($"Length of config values is not equals to server version! (value={GetConfig(aConfigId)})", "[RemoteConfig]");
            }
        }

        /// <summary>
        ///     Извлекает конфиг как числовое значение.
        /// </summary>
        /// <param name="aConfigId">Идентификатор конфига.</param>
        /// <typeparam name="T">Enum</typeparam>
        /// <returns>Извлеченное значение.</returns>
        public static int GetConfigAsInt<T>(T aConfigId) where T : Enum
        {
            return int.TryParse(GetConfig(aConfigId), out int result) ? result : -1;
        }

        /// <summary>
        ///     Извлекает список числовых значений. Список дефолтных значений
        ///     должен соотвествовать по длине списку значений с сервера.
        /// </summary>
        /// <param name="aConfigId">Идентификатор конфига.</param>
        /// <param name="aSeparator">Разделитель.</param>
        /// <param name="aResult">Дефолтные значения.</param>
        /// <typeparam name="T">Enum</typeparam>
        public static void GetConfigAsInt<T>(T aConfigId, char aSeparator, ref int[] aResult) where T : Enum
        {
            string[] arr = GetConfig(aConfigId).Split(aSeparator);
            if (arr.Length == aResult.Length)
            {
                for (int i = 0, n = aResult.Length; i < n; i++)
                {
                    if (int.TryParse(arr[i], out int value))
                    {
                        aResult[i] = value;
                    }
                }
            }
            else
            {
                ADebug.Warning($"Length of config values is not equals to server version! (value={GetConfig(aConfigId)})", "[RemoteConfig]");
            }
        }

        /// <summary>
        ///     Возвращает экземпляр конфига из списка.
        /// </summary>
        /// <param name="aConfigId">Идентификатор конфига.</param>
        /// <typeparam name="T">Enum</typeparam>
        /// <returns>Экземпляр теста в списке тестов.</returns>
        public static ConfigItem GetConfigItem<T>(T aConfigId) where T : Enum
        {
            if (!isInitialized)
            {
                return default(ConfigItem);
            }

            var currentTestName = aConfigId.ToString();
            var index = Array.FindIndex(instanceInner.configs, x => x.name.Equals(currentTestName));
            if (index >= 0 && index < instanceInner.configs.Length)
            {
                return instanceInner.configs[index];
            }

            ADebug.Error($"Can't find `{aConfigId}` test! ({index})", "[RemoteConfig]");
            return default(ConfigItem);
        }

        /// <summary>
        ///     Возвращает список всех доступных ключей для А/Б теста.
        /// </summary>
        /// <param name="aConfigId">Идентификатор конфига.</param>
        /// <typeparam name="T">Enum</typeparam>
        /// <returns>Массив ключей.</returns>
        public static string[] GetKeys<T>(T aConfigId) where T : Enum
        {
            if (!isInitialized)
            {
                return null;
            }

            var config = GetConfigItem(aConfigId);
            var result = new string[config.decisions.Length];
            for (int i = 0, n = result.Length; i < n; i++)
            {
                result[i] = config.decisions[i].key;
            }

            return result;
        }

        /// <summary>
        ///     Возвращает текущее решение для А/Б теста.
        /// </summary>
        /// <param name="aConfigId">Идентификатор конфига.</param>
        /// <typeparam name="T">Enum</typeparam>
        /// <returns>Экземпляр теста в списке тестов.</returns>
        public static Decision GetDecision<T>(T aConfigId) where T : Enum
        {
            if (!isInitialized)
            {
                return null;
            }

            var config = GetConfigItem(aConfigId);
            if (config.kind != Kind.AbTest)
            {
                ADebug.Warning($"Requesting `{aConfigId.ToString()}` as ABTest value but it's a `{config.kind}` value.", "[RemoteConfig]");
                return null;
            }

            string decisionKey = config.defaultValue;

#if GAMEANALYTICS
            if (GameAnalytics.IsRemoteConfigsReady())
            {
                decisionKey = GameAnalytics.GetRemoteConfigsValueAsString(
                    aConfigId.ToString(),
                    config.defaultValue
                );
            }
#endif
            if (DEBUG_KEYS.ContainsKey(aConfigId.ToString()))
            {
                decisionKey = DEBUG_KEYS[aConfigId.ToString()];
                ADebug.Verbose($"Select decision `{decisionKey}` by debug key.", "[RemoteConfig]");
            }
            else
            {
                ADebug.Verbose($"Select decision `{decisionKey}`.", "[RemoteConfig]");
            }

            // Select decision.
            // ----------------
            var decisionIndex = Array.FindIndex(config.decisions, x => x.key.Equals(decisionKey));
            if (decisionIndex >= 0 && decisionIndex < config.decisions.Length)
            {
                return config.decisions[decisionIndex].decision;
            }

            // If previous decision not found, select default decision.
            // --------------------------------------------------------
            ADebug.Warning($"Can't find `{decisionKey}` decision! Try to select default decision.", "[RemoteConfig]");
            decisionKey = config.defaultValue;
            decisionIndex = Array.FindIndex(config.decisions, x => x.key.Equals(decisionKey));
            if (decisionIndex >= 0 && decisionIndex < config.decisions.Length)
            {
                ADebug.Verbose($"Selected default `{decisionKey}` decision.", "[RemoteConfig]");
                return config.decisions[decisionIndex].decision;
            }

            return null;
        }

        #endregion Public Methods

        #region Private Methods

        // ..

        #endregion Private Methods

        #region Event Handlers

        private void RemoteConfigUpdatedHandler()
        {
            ADebug.Verbose("Got configuration from GA.", "[RemoteConfig]");

#if GAMEANALYTICS
            string json = GameAnalytics.GetRemoteConfigsContentAsString();
            ADebug.Verbose($"JSON: {json}", "[RemoteConfig]");
#endif
            EventConfigUpdate?.Invoke();
            _configUpdateCallback?.Invoke();
            _configUpdateCallback = null;
        }

        #endregion Event Handlers
    }
}