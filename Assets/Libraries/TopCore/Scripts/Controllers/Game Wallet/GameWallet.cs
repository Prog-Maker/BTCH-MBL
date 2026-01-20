// ReSharper disable UnusedMember.Global

using System;
using System.Collections.Generic;
using System.Linq;
using Anthill.Inject;
using NaughtyAttributes;
using TopCore.Audio;
using TopCore.UI;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     GameWallet v.1.1.1 | 18.01.2024
    ///     Кошелек для игровых валют и ресурсов
    ///     History
    ///     v.1.1.0 [23.01.2024] - объеденил int и long чтобы проще было пользоваться
    ///     v.1.1.1 [01.02.2024] - добавил проверку на дефайн USE_I2_LOCALIZATION
    /// </summary>
    [DefaultExecutionOrder(-9998)]
    public class GameWallet : MonoBehaviour
    {
        public static event Action<CurrencyNameEnum> EventCurrencyChanged;
        public static event Action<CurrencyNameEnum, EBigInteger> EventCurrencyChangedValue;

        [Expandable] public GameWalletData gameWalletData;
        public bool saveOnQuit;
        private static GameWalletData _walletData;

        #region Injects

        [Inject] private static Game _game;
        [Inject] private static CameraController _cameraController;
        [Inject] private static SoundManager _soundManager;

        #endregion Injects

        private static int _lastAudioId;
        private static IntVariableUIEffect[] _currencyVariables;
        public static bool isInitialized { get; private set; }

        private void Awake()
        {
            AntInject.Inject(this);
            _walletData = gameWalletData;
            _walletData.ResetTempVariables();
            if (saveOnQuit)
            {
                SetManualSaveModeToVariables();
            }
            isInitialized = true;
        }
#if !UNITY_EDITOR
        private void OnApplicationFocus(bool hasFocus)
        {
            if (saveOnQuit && !hasFocus)
            {
                SaveVariables();
            }
        }
#endif

#if UNITY_EDITOR
        private void OnApplicationQuit()
        {
            if (saveOnQuit)
            {
                SaveVariables();
            }
        }
#endif

        private void SaveVariables()
        {
            var variables = _walletData.GetAllVariables();
            foreach (var variable in variables)
            {
                switch (variable.currencyVariableType)
                {
                    case CurrencyVariableType.Int:
                        variable.currencyVariableI.SaveManual();
                        break;
                    case CurrencyVariableType.Long:
                        variable.currencyVariableL.SaveManual();
                        break;
                    case CurrencyVariableType.BigInteger:
                        variable.currencyVariableB.SaveManual();
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        private void SetManualSaveModeToVariables()
        {
            var variables = _walletData.GetAllVariables();
            foreach (var variable in variables)
            {
                switch (variable.currencyVariableType)
                {
                    case CurrencyVariableType.Int:
                        variable.currencyVariableI.manualSave = true;
                        break;
                    case CurrencyVariableType.Long:
                        variable.currencyVariableL.manualSave = true;
                        break;
                    case CurrencyVariableType.BigInteger:
                        variable.currencyVariableB.manualSave = true;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }
        }

        public static void SetBalance(CurrencyNameEnum currency, long value)
        {
            var currencyData = GetCurrencyData(currency);
            currencyData.SetValue(value);
            EventCurrencyChanged?.Invoke(currency);
        }

        public static void ChangeBalance(CurrencyNameEnum currency, long value)
        {
            var currencyData = GetCurrencyData(currency);
            currencyData.AddValue(value);
            EventCurrencyChanged?.Invoke(currency);
            EventCurrencyChangedValue?.Invoke(currency, value);
        }

        public static void ChangeBalance(CurrencyNameEnum currency, EBigInteger value)
        {
            var currencyData = GetCurrencyData(currency);
            currencyData.AddValue(value);
            EventCurrencyChanged?.Invoke(currency);
            EventCurrencyChangedValue?.Invoke(currency, value);
        }

        public static bool HasCurrency(CurrencyNameEnum currency, long value)
        {
            return GetCurrencyData(currency).HasEnoughtValue(value);
        }

        public static bool HasCurrency(CurrencyNameEnum currency, EBigInteger value)
        {
            return GetCurrencyData(currency).HasEnoughtValue(value);
        }

        public static T GetCurrencyBalance<T>(CurrencyNameEnum currency)
        {
            return GetCurrencyData(currency).GetValue<T>();
        }

        public static int GetCurrencyIconIndex(CurrencyNameEnum currency)
        {
            return GetCurrencyData(currency).tmpIconIndex;
        }

        public static string GetCurrencySound(CurrencyNameEnum currency)
        {
            return GetCurrencyData(currency).pickUpSound;
        }

        public static string GetCurrencyTitle(CurrencyNameEnum currency)
        {
            return GetCurrencyData(currency).title;
        }

        public static string GetPriceText(Price price)
        {
            bool hasCurrency = HasCurrency(price.currency, price.amount);
            return hasCurrency
                       ? string.Format(_walletData.priceStringFormat, GetCurrencyIconIndex(price.currency), price.amount)
                       : string.Format(_walletData.priceNoCurrencyStringFormat, GetCurrencyIconIndex(price.currency), price.amount);
        }

        public static void CollectCurrency(CurrencyNameEnum currency, long value, int spawnItemsCount, RectTransform spawnPosition, Action completeCallback = null)
        {
            var startPos = _cameraController.uiCamera.WorldToScreenPoint(spawnPosition.transform.position);
            CollectCurrency(currency, value, spawnItemsCount, startPos, completeCallback);
        }

        public static void CollectCurrency(CurrencyNameEnum currency, long value, int spawnItemsCount, Vector3 positionInScreenSpace, Action completeCallback = null)
        {
            //var spawnPosition = positionInScreenSpace.ToNguiSpaceFromScreenSpace(_game.UiRoot.transform, _game.UiCamera.cachedCamera);
            var currencyVariable = GetCurrencyVariable(currency);
            var endPos = GetCurrencyIconPosition(currency);
            var currencyData = GetCurrencyData(currency);
            long totalCount = value;
            int denomination = (int)(value / spawnItemsCount);
            int coinsCount = spawnItemsCount;
            if (coinsCount <= 0)
            {
                coinsCount = 1;
            }

            Menu.Get<FlyingCoinsController>()
                .SpawnCoins(
                    // Спавним летающие монетки.
                    coinsCount,
                    positionInScreenSpace,
                    endPos,
                    currency
                ).OnCoinComplete(currency, FlyComplete);

            return;

            void FlyComplete(bool isLast)
            {
                if (_soundManager.IsAudioClipPlaying(_lastAudioId))
                {
                    _lastAudioId = _soundManager.PlayAudioClip(currencyData.pickUpSound, 0.5f);
                }

                totalCount -= denomination;
                currencyData.AddValue(denomination);
                currencyVariable.Animate();
                if (!isLast)
                {
                    return;
                }

                currencyData.AddValue(totalCount);
                currencyVariable.Animate();
                completeCallback?.Invoke();
            }
        }

        public static Dictionary<CurrencyNameEnum, T> GetBalances<T>()
        {
            var allCurrencies = new Dictionary<CurrencyNameEnum, T>();

            _walletData.currencies.ToList().ForEach(c => allCurrencies.Add(c.currencyName, c.GetValue<T>()));
            _walletData.resources.ToList().ForEach(c => allCurrencies.Add(c.currencyName, c.GetValue<T>()));

            return allCurrencies;
        }

        public static CurrencyData GetCurrencyData(CurrencyNameEnum currency)
        {
            if (_walletData == null)
            {
                Debug.Log("WalletData is null. Change DefaultExecutionOrder.");
                return null;
            }

            var currencyData = _walletData.currencies.FirstOrDefault(c => c.currencyName == currency);
            if (currencyData != null)
            {
                return currencyData;
            }

            currencyData = _walletData.resources.FirstOrDefault(c => c.currencyName == currency);
            if (currencyData != null)
            {
                return currencyData;
            }

            currencyData = _walletData.tempStorage.FirstOrDefault(c => c.currencyName == currency);
            if (currencyData != null)
            {
                return currencyData;
            }

            throw new NullReferenceException($"Currency data in GameManager.currencies for {currency} not found.");
        }

        public static void SetCurrencyMaxValue(CurrencyNameEnum currency, long value)
        {
            var currencyData = GetCurrencyData(currency);
            currencyData.SetMaxValue(value);
        }

        public static T GetCurrencyMaxValue<T>(CurrencyNameEnum currency)
        {
            var currencyData = GetCurrencyData(currency);
            return currencyData.GetMaxValue<T>();
        }

        public static Sprite GetCurrencyIcon(CurrencyNameEnum currency)
        {
            return GetCurrencyData(currency).currencyIcon;
        }

        public static void SetCurrencyVariables(IntVariableUIEffect[] intVariables)
        {
            _currencyVariables = intVariables;
        }

        public static void StopCollectAnimation()
        {
            foreach (var currencyVariable in _currencyVariables)
            {
                currencyVariable.StopAnimation();
            }
        }

        #region Private Methods

        //private void InitializeInstance()
        //{
        //    if (instance == null)
        //    {
        //        instance = (GameWallet)FindObjectOfType(typeof(GameWallet));

        //        if (FindObjectsOfType(typeof(GameWallet)).Length > 1)
        //        {
        //            Debug.LogError("[Singleton] Something went really wrong " +
        //                           " - there should never be more than 1 singleton!" +
        //                           " Reopening the scene might fix it.");
        //        }

        //        if (instance == null)
        //        {
        //            var singleton = new GameObject();
        //            instance = singleton.AddComponent<GameWallet>();
        //            singleton.name = "GameWallet";

        //            DontDestroyOnLoad(singleton);

        //            Debug.LogWarning("[Singleton] An instance of GameWallet is needed in the scene, so it was created with DontDestroyOnLoad.");
        //        }
        //        else
        //        {
        //            Debug.Log($"[Singleton] Using instance already created {instance.gameObject.name}");
        //        }
        //    }
        //}

        public static IntVariableUIEffect GetCurrencyVariable(CurrencyNameEnum currency)
        {
            if (_currencyVariables == null)
            {
                throw new NullReferenceException("CurrencyVariables is not set in GameWallet");
            }

            var currencyVariable = _currencyVariables.FirstOrDefault(v => v.currencyName == currency);
            return currencyVariable == null
                       ? throw new NullReferenceException($"Currency {currency} not found in currencyVariables (GameWallet)")
                       : currencyVariable;
        }

        private static Vector3 GetCurrencyIconPosition(CurrencyNameEnum currency)
        {
            return _cameraController.uiCamera.WorldToScreenPoint(GetCurrencyVariable(currency).icon.transform.position);
        }

        #endregion Private Methods
    }
}