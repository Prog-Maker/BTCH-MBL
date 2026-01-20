using I2.Loc;
using System;
using TMPro;
using TopCore;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class TradingSlotElement : MonoBehaviour
    {
        public const float MAX_UPDATE_INTERVAL = 3f;
        public const float UPDATE_INTERVAL_PER_RANK = 0.05f;

        [Header("Collect")]
        public GameObject collectPanel;
        public Image collectCurrencyIconImage;
        public TMP_Text saveText;
        public LocalizedString saveTerm;
        public ProgressBarUI progressBar;

        [Header("Trade")]
        public GameObject tradePanel;
        public Image tradeCurrencyIconImage;
        public TMP_Text bonusText;
        public LocalizedString secondTerm;
        public Button tradeButton;
        public TMP_Text priceText;

        [Header("MaxReached")]
        public GameObject maxReachedPanel;

        private CurrencyNameEnum _currencyName;

        private EBigInteger _amountToTrade;
        private (EBigInteger, int, int) _amounts;

        private bool _isMaxReached;
        private PlayerData _playerData;
        private TradeProgressionData _tradeProgressionData;
        private float _updateTimer;

        #region Unity Calls

        


        private void OnEnable()
        {
            GameWallet.EventCurrencyChanged += CurrencyChangedHandler;
            tradeButton.onClick.AddListener(BuyHandler);
        }

        private void OnDisable()
        {
            GameWallet.EventCurrencyChanged -= CurrencyChangedHandler;
            tradeButton.onClick.RemoveListener(BuyHandler);
        }

        private void Update()
        {
            _updateTimer -= Time.deltaTime;
        }
        #endregion nity Calls

        public void Init(CurrencyNameEnum currencyName)
        {
            _currencyName = currencyName;
            _playerData = Settings.Get<PlayerData>();
            _tradeProgressionData = Settings.Get<CalculationsLibrary>().tradeProgressionData;
            int rank = _playerData.rank;
            if (Settings.Get<CalculationsLibrary>().tradeProgressionData.IsMaxTrade(rank))
            {
                _isMaxReached = true;
            }
            else
            {
                tradeCurrencyIconImage.sprite = GameWallet.GetCurrencyIcon(CurrencyNameEnum.Energy);
            }

            UpdateUI(true);
        }

        public void ForceUpdatePrice()
        {
            UpdateUI(true);
        }

        #region Private Methods
        
        private void UpdateState()
        {
            var balance = GameWallet.GetCurrencyBalance<EBigInteger>(_currencyName);
            if (_isMaxReached)
            {
                collectPanel.SetActive(false);
                tradePanel.SetActive(false);
                maxReachedPanel.SetActive(true);
            }
            else if (balance >= _amountToTrade)
            {
                collectPanel.SetActive(false);
                tradePanel.SetActive(true);
                tradeButton.interactable = true;
                maxReachedPanel.SetActive(false);
            }
            else
            {
                collectPanel.SetActive(true);
                tradePanel.SetActive(false);
                maxReachedPanel.SetActive(false);
            }
        }

        private void UpdateUI(bool forceUpdate)
        {
            if (!forceUpdate && _updateTimer > 0)
            {
                return;
            }

            _updateTimer = UPDATE_INTERVAL_PER_RANK * _playerData.rank;
            if (_updateTimer > MAX_UPDATE_INTERVAL)
            {
                _updateTimer = MAX_UPDATE_INTERVAL;
            }
            //Debug.Log($"Update Traiding slots");

            _amounts = GetAmountsOptimized(); //GetAmounts();
            int tradeIndex = _playerData.GetTradeIndex(_currencyName);
            _amountToTrade = _tradeProgressionData.GetCurrencyAmount(tradeIndex);

            collectCurrencyIconImage.sprite = GameWallet.GetCurrencyIcon(_currencyName);
            saveText.text = $"{saveTerm} {_amounts.Item1.ToRoundedString()}";
            //saveText.text = $"{saveTerm} {_amountToTrade.ToRoundedString()}";

            //int energyBonus = _tradeProgressionData.GetEnergyBonus(_currencyName, tradeIndex);
            int currencyIconIndex = GameWallet.GetCurrencyIconIndex(_currencyName);
            priceText.text = $"<sprite={currencyIconIndex}> {_amounts.Item1.ToRoundedString()}";
            //bonusText.text = $"+{energyBonus}/{secondTerm}";
            bonusText.text = $"+{_amounts.Item2}/{secondTerm}";

            var balance = GameWallet.GetCurrencyBalance<EBigInteger>(_currencyName);
            float progress = balance.DivideAndToFloat(_amountToTrade);
            //Debug.Log($"UpdateUI  _currencyName = {_currencyName} progress = {progress}");
            progressBar.SetValue(progress, true);
            UpdateState();
        }

        private Tuple<EBigInteger, int, int> GetAmounts()
        {
            int tradeIndex = _playerData.GetTradeIndex(_currencyName);
            var amount = _tradeProgressionData.GetCurrencyAmount(tradeIndex);
            int energy = _tradeProgressionData.GetEnergyBonus(_currencyName, tradeIndex);
            while (amount <= GameWallet.GetCurrencyBalance<EBigInteger>(_currencyName))
            {
                tradeIndex++;
                var nextAmount = _tradeProgressionData.GetCurrencyAmount(tradeIndex);
                if (amount + nextAmount > GameWallet.GetCurrencyBalance<EBigInteger>(_currencyName))
                {
                    break;
                }

                amount += nextAmount;
                energy += _tradeProgressionData.GetEnergyBonus(_currencyName, tradeIndex);
            }

            return new Tuple<EBigInteger, int, int>(amount, energy, tradeIndex + 1);
        }

        private (EBigInteger amount, int energy, int tradeIndex) GetAmountsOptimized()
        {
            int tradeIndex = _playerData.GetTradeIndex(_currencyName);
            //Debug.Log($"GetAmountsOptimized: tradeIndex = {tradeIndex}");
            var amount = _tradeProgressionData.GetCurrencyAmount(tradeIndex);
            int energy = _tradeProgressionData.GetEnergyBonus(_currencyName, tradeIndex);
            var currentBalance = GameWallet.GetCurrencyBalance<EBigInteger>(_currencyName);

            while (amount <= currentBalance)
            {
                tradeIndex++;
                var nextAmount = _tradeProgressionData.GetCurrencyAmount(tradeIndex);

                if (amount + nextAmount > currentBalance)
                {
                    break;
                }

                amount += nextAmount;
                energy += _tradeProgressionData.GetEnergyBonus(_currencyName, tradeIndex);
            }

            return (amount, energy, tradeIndex);
        }

        #endregion Private Methods

        #region Event Handlers

        private void BuyHandler()
        {
            if (!GameWallet.HasCurrency(_currencyName, _amounts.Item1))
            {
                UpdateUI(true);
                return;
            }
            tradeButton.interactable = false;
            //_amounts = GetAmountsOptimized();
            Debug.Log($"BuyHandler: cost = {_amounts.Item1} energy bonus = {_amounts.Item2} curIndex = {_playerData.GetTradeIndex(CurrencyNameEnum.Btc)} next Index = {_amounts.Item3}");
            int tradeIndex = _playerData.GetTradeIndex(_currencyName);
            _playerData.energyInSecondBonus += _amounts.Item2;
            _playerData.Trade(_currencyName, _amounts.Item3);
            _updateTimer = 0;
            GameWallet.ChangeBalance(_currencyName, -_amounts.Item1);
            UpdateUI(true);
        }

        
        private void CurrencyChangedHandler(CurrencyNameEnum currencyName)
        {
            if (currencyName != _currencyName)
            {
                return;
            }

            UpdateUI(false);
        }

        #endregion Event Handlers
    }
}