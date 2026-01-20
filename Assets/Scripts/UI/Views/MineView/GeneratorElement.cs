using System;
using System.Linq;
using Anthill.Inject;
using I2.Loc;
using StandaloneHumster;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class GeneratorElement : MonoBehaviour
    {
        #region Inner Classes
        [Serializable]
        public class ButtonSprites
        {
            public CurrencyNameEnum industry;
            public Sprite[] buttonSprites; 
        }

        #endregion Inner Classes
        public event Action<GeneratorData> EventGenerateClick;
        public event Action<GeneratorData, EBigInteger> EventBuyClick;
        public event Action<GeneratorData> EventInfoClick;
        public event Action<GeneratorData> EventGenerateComplete;
        public event Action<GeneratorData> EventCollectNodes;

        public Button generateButton;
        public HighlightButton generateHighlightButton;
        public GeneratorBuyButton buyButton;
        public Button infoButton;
        public Button cardUpgradeReadyButton;
        public GameObject cardUpgradeReadyHighlight;
        public GameObject generatorContainer;
        public Image generatorBackgroundImage;
        public Image generatorIcon;
        public Image generateProgress;
        public Image generateProgressFast;
        public TMP_Text timeText;
        public TMP_Text resourcesAmountText;
        public ResourceProgressBar resourcesProgressBar;
        public TMP_Text buyButtonText;
        public CurrencyVariableUI currencyVariableUI;
        public ButtonSprites[] allButtonSprites;

        [Header("Locked Panel")]
        public GameObject lockedContainer;
        public GameObject balanceContainer;
        public GameObject lockedPanel;
        public TMP_Text lockedTitleText;
        public TMP_Text unlockPriceText;
        public TMP_Text lockedByRankText;

        public CollectNodeElement collectNodeElement;
        public GameObject progressContainer;
        public PricePopUpElement pricePopUpElement;
        public string generatorId => _generatorData.id;

        [Inject] private MineGenerator _mineGenerator;
        [Inject] private MissionMaster _missionMaster;
        private GeneratorData _generatorData;
        private GameSettings _gameSettings;
        private PlayerData _playerData;
        private FlyingLabelController _flyingLabelController;
        private bool _isGenerating;
        private BuyMultiplierValue _buyMultiplierValue;
        private bool _autoGenerate;
        private int _lastSeconsProgress;
        private bool? _isLocked;
        private Sprite[] _buttonSprites; 
        #region Unity Calls

        private void Awake()
        {
            this.InjectMono();
            generateProgressFast.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            AddListeners();
        }

        private void OnDisable()
        {
            RemoveListeners();
            RemoveCurrencyListeners();
        }

        #endregion Unity Calls

        public void Prepare(GeneratorData generatorData, CurrencyNameEnum industryCurrency)
        {
            _buttonSprites = allButtonSprites.FirstOrDefault(s => s.industry == industryCurrency)?.buttonSprites;
            if (_buttonSprites == null)
            {
                throw new NullReferenceException($"Button sprites for industryCurrency = {industryCurrency} not found in GeneratorElement");
            }

            _gameSettings = Settings.Get<GameSettings>();
            _playerData = Settings.Get<PlayerData>();
            _flyingLabelController = Menu.Get<FlyingLabelController>();
            _generatorData = generatorData;
            generatorIcon.sprite = generatorData.icon;
            var currencyData = GameWallet.GetCurrencyData(generatorData.resourceName);
            currencyVariableUI.SetCurrencyVariable(currencyData.currencyVariableB);
            generateProgress.fillAmount = 0f;
            _autoGenerate = _generatorData.isAutoGenerate;
            _isGenerating = _mineGenerator.IsGeneratorActive(generatorId);
            collectNodeElement.Hide();
            UpdateGeneratorProgressBar();
            UpdateUI();
            AddCurrencyListeners();
            ChangeGenerateBackSprite(_isGenerating);
            ShowPricePopUpElement(false, true);
            UpdateGenerateButtonState();
            //generatorBackgroundImage.color = industryColor;
            if (_autoGenerate && !_generatorData.IsLocked())
            {
                generatorBackgroundImage.sprite = _buttonSprites[0];
                //StartGenerate();
            }
        }

        private void UpdateGeneratorProgressBar()
        {
            if (generateProgressFast.gameObject.activeSelf)
            {
                return;
            }

            float time = _generatorData.GetProductionTime();
            generateProgress.gameObject.SetActive(time >= _gameSettings.secondsToFastProgressBar);
            timeText.gameObject.SetActive(time >= _gameSettings.secondsToFastProgressBar);
            generateProgressFast.gameObject.SetActive(time < _gameSettings.secondsToFastProgressBar);
            UpdateProgressText(time);
        }

        public void SetBuyMultiplier(BuyMultiplierValue buyMultiplierValue)
        {
            _buyMultiplierValue = buyMultiplierValue;
            UpdateUI();
        }

        public void UpdateValues(EBigInteger min, EBigInteger max)
        {
            resourcesProgressBar.UpdateValues(min, max);
            UpdateProgressBarValue();
        }

        public void ShowCardUpgradeButton(bool value)
        {
            cardUpgradeReadyButton.gameObject.SetActive(value);
            cardUpgradeReadyHighlight.gameObject.SetActive(value);
        }

        #region Private Methods

        private void AddListeners()
        {
            generateButton.onClick.AddListener(GenerateButtonHandler);
            infoButton.onClick.AddListener(InfoHandler);
            cardUpgradeReadyButton.onClick.AddListener(CardUpgradeReadyHandler);
            buyButton.EventClick += BuyHandler;
            buyButton.EventClickInactive += ShowPricePopUpHandler;
            collectNodeElement.EventClick += CollectNodesHandler;
            _mineGenerator.EventStartGenerate += StartGenerateHandler;
            _mineGenerator.EventGenerateProgress += GenerateProgressHandler;
            _mineGenerator.EventGenerateCompleted += GenerateCompleteHandler;
        }

        private void AddCurrencyListeners()
        {
            foreach (var buyCost in _generatorData.buyCosts)
            {
                var variable = GameWallet.GetCurrencyData(buyCost.currency);
                variable.currencyVariableB.EventDataChanged += UpdateUI;
            }

            foreach (var unlockResource in _generatorData.unlockResources)
            {
                var variable = GameWallet.GetCurrencyData(unlockResource.currency);
                variable.currencyVariableB.EventDataChanged += CardCollectedHandler;
            }

            if (_generatorData.card)
            {
                _generatorData.card.EventCollected += CardCollectedHandler;
                _generatorData.card.EventUpgrade += CardUpgradeHandler;
            }
        }

        private void RemoveListeners()
        {
            generateButton.onClick.RemoveListener(GenerateButtonHandler);
            infoButton.onClick.RemoveListener(InfoHandler);
            cardUpgradeReadyButton.onClick.RemoveListener(CardUpgradeReadyHandler);
            buyButton.EventClick -= BuyHandler;
            buyButton.EventClickInactive -= ShowPricePopUpHandler;
            collectNodeElement.EventClick -= CollectNodesHandler;

            _mineGenerator.EventStartGenerate -= StartGenerateHandler;
            _mineGenerator.EventGenerateProgress -= GenerateProgressHandler;
            _mineGenerator.EventGenerateCompleted -= GenerateCompleteHandler;
        }

        private void RemoveCurrencyListeners()
        {
            if (_generatorData == null)
            {
                return;
            }

            foreach (var buyCost in _generatorData.buyCosts)
            {
                var variable = GameWallet.GetCurrencyData(buyCost.currency);
                variable.currencyVariableB.EventDataChanged -= UpdateUI;
            }

            foreach (var unlockResource in _generatorData.unlockResources)
            {
                var variable = GameWallet.GetCurrencyData(unlockResource.currency);
                variable.currencyVariableB.EventDataChanged -= CardCollectedHandler;
            }

            if (_generatorData.card)
            {
                _generatorData.card.EventCollected -= CardCollectedHandler;
                _generatorData.card.EventUpgrade -= CardUpgradeHandler;
            }
        }

        private void UpdateLockedState(bool isLocked, bool isLockedByRank)
        {
            UpdateGenerateButtonState(isLocked);
            if (_isLocked == isLocked)
            {
                return;
            }

            _isLocked = isLocked;
            generatorContainer.SetActive(!isLocked);
            lockedContainer.SetActive(isLocked);
            balanceContainer.SetActive(!isLockedByRank);
            lockedPanel.SetActive(isLocked);
            generatorIcon.SetAlpha(isLocked ? 0.2f : 1f);
            generatorBackgroundImage.enabled = !isLocked;

            if (isLocked)
            {
                lockedTitleText.text = $"{ScriptLocalization.Labels.Unlock} {_generatorData.title}";
                unlockPriceText.text = $"{ScriptLocalization.Labels.Save} {_generatorData.GetUnlockPriceText()}";
                lockedByRankText.gameObject.SetActive(false);
                lockedTitleText.gameObject.SetActive(true);
                unlockPriceText.gameObject.SetActive(true);
            }

            if (isLockedByRank)
            {
                lockedByRankText.text = string.Format(ScriptLocalization.Labels.LockedByRank, _generatorData.unlockRank);
                lockedByRankText.gameObject.SetActive(true);
                lockedTitleText.gameObject.SetActive(false);
                unlockPriceText.gameObject.SetActive(false);
            }

            if (_isLocked == false)
            {
                _missionMaster.CallEventGeneratorUnlocked(_generatorData);
            }
        }

        private void UpdateGenerateButtonState(bool isLocked = false)
        {
            if (_autoGenerate)
            {
                generateButton.interactable = collectNodeElement.isVisible;
                if (generateHighlightButton)
                {
                    generateHighlightButton.Deactivate();
                }
            }
            else
            {
                if (isLocked)
                {
                    generateButton.interactable = false;
                }
                else
                {
                    generateButton.interactable = !_isGenerating || collectNodeElement.isVisible;
                }
            }
        }

        private void UpdateUI()
        {
            bool isLockedByRank = _generatorData.unlockRank > _playerData.rank;
            if (_isLocked is null or true)
            {
                UpdateLockedState(_generatorData.IsLocked(), isLockedByRank);
            }

            UpdateBuyButtonState();
            UpdateBuyCountText();
            UpdateGeneratedResourcesCount();
        }

        private void UpdateBuyButtonState()
        {
            bool isCanBuy = IsHaveResourcesToBuy();
            buyButton.SetInteractable(isCanBuy);
            if (isCanBuy && pricePopUpElement.isVisible)
            {
                ShowPricePopUpElement(false, true);
            }
        }

        private bool IsHaveResourcesToBuy()
        {
            var buyCosts = _generatorData.GetCostsWithBonus();
            return buyCosts.All(buyCost => GameWallet.HasCurrency(buyCost.currency, buyCost.cost));
        }

        private void UpdateBuyCountText()
        {
            var amount = GetBuyAmount();
            buyButtonText.text = $"{ScriptLocalization.Labels.Buy}: {_generatorData.title} x{amount.ToRoundedString()}";
        }

        private EBigInteger GetBuyAmount()
        {
            EBigInteger amount;
            switch (_buyMultiplierValue)
            {
                case BuyMultiplierValue.One:
                    amount = 1;
                    break;

                case BuyMultiplierValue.OnePercent:
                    amount = GetCountByPercent(1);
                    break;
                case BuyMultiplierValue.TenPercent:
                    amount = GetCountByPercent(10);
                    break;

                case BuyMultiplierValue.FiftyPercent:
                    amount = GetCountByPercent(50);
                    break;

                case BuyMultiplierValue.Max:
                    amount = GetCountByPercent(100);
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return amount;
        }

        private EBigInteger GetCountByPercent(int percent)
        {
            EBigInteger countToBuy = null;
            var buyCosts = _generatorData.GetCostsWithBonus();
            foreach (var buyCost in buyCosts)
            {
                var currencyCount = GameWallet.GetCurrencyBalance<EBigInteger>(buyCost.currency);
                var currencyAmountToBuy = currencyCount * ((float)percent / 100);
                var countToBuyWitCurrency = currencyAmountToBuy / buyCost.cost;
                //Debug.Log($"GetCountByPercent: buyCost.currency = {buyCost.currency} currencyCount = {currencyCount} currencyAmountToBuy = {currencyAmountToBuy} countToBuyWitCurrency = {countToBuyWitCurrency} countToBuy = {countToBuy}");
                if (countToBuy == null || countToBuyWitCurrency < countToBuy)
                {
                    countToBuy = countToBuyWitCurrency;
                }
            }

            //Debug.Log($"GetCountByPercent: percent = {percent} countToBuy = {countToBuy}");
            foreach (var buyCost in buyCosts)
            {
                //Debug.Log($"buyCosts: currency = {buyCost.currency} cost = {buyCost.cost}");
                if (GameWallet.HasCurrency(buyCost.currency, countToBuy * buyCost.cost))
                {
                    continue;
                }

                var balance = GameWallet.GetCurrencyBalance<EBigInteger>(buyCost.currency);
                countToBuy = balance / buyCost.cost;
            }

            if (countToBuy <= 0)
            {
                countToBuy = 1;
            }

            return countToBuy;
        }

        private void UpdateGeneratedResourcesCount()
        {
            var amount = GameWallet.GetCurrencyBalance<EBigInteger>(_generatorData.resourceName) * _generatorData.GetProductionCount();
            int currencyIconIndex = GameWallet.GetCurrencyIconIndex(_generatorData.generateResourceName);
            resourcesAmountText.text = $"<sprite={currencyIconIndex}> {amount.ToRoundedString()}";
        }

        private void UpdateProgressBarValue()
        {
            resourcesProgressBar.UpdateProgress(GameWallet.GetCurrencyBalance<EBigInteger>(_generatorData.resourceName));
        }

        private void UpdateProgressText(float seconds)
        {
            int secondsInt = Mathf.RoundToInt(seconds);
            if (secondsInt == _lastSeconsProgress)
            {
                return;
            }

            _lastSeconsProgress = secondsInt;
            timeText.text = $"{secondsInt}{ScriptLocalization.Labels.SecondsShort}";
        }

        private void Generate()
        {
            if (_isGenerating)
            {
                return;
            }

            if (!GameWallet.HasCurrency(_generatorData.resourceName, 1))
            {
                return;
            }

            ChangeGenerateBackSprite(true);
            _isGenerating = true;
            UpdateGeneratorProgressBar();
            //Debug.Log($"Generate: _generatorData = {_generatorData.id} IsLocked = {_generatorData.IsLocked()}");

            _mineGenerator.StartGenerate(generatorId);
        }

        private void ChangeGenerateBackSprite(bool isActive)
        {
            if (_autoGenerate)
            {
                return;
            }

            //Debug.Log($"ChangeGenerateBackSprite: isActive = {isActive}");
            generatorBackgroundImage.sprite = isActive ? _buttonSprites[0] : _buttonSprites[1];
        }

        private void StartGenerate()
        {
            if (_generatorData.IsLocked())
            {
                return;
            }

            if (_autoGenerate && _isGenerating)
            {
                return;
            }

            Generate();
            EventGenerateClick?.Invoke(_generatorData);
        }

        #endregion Private Methods

        #region Event Handlers

        private void GenerateButtonHandler()
        {
            if (collectNodeElement.gameObject.activeSelf)
            {
                CollectNodesHandler();
            }
            ShowPricePopUpElement(false);

            ShowPricePopUpElement(false);
            StartGenerate();
            UpdateGenerateButtonState();
        }

        private void BuyHandler()
        {
            ShowPricePopUpElement(false);
            var buyAmount = GetBuyAmount();
            EventBuyClick?.Invoke(_generatorData, buyAmount);
            UpdateProgressBarValue();
            ShowBattleText(buyAmount);
            UpdateGenerateButtonState();
        }

        private void ShowPricePopUpHandler()
        {
            if (pricePopUpElement.isVisible)
            {
                return;
            }

            ShowPricePopUpElement(true);
        }

        private void ShowPricePopUpElement(bool value, bool instant = false)
        {
            //Debug.Log($"ShowPricePopUpElement: value = {value} instant = {instant}");
            if (value)
            {
                if (pricePopUpElement.isVisible)
                {
                    return;
                }

                var buyCosts = _generatorData.GetCostsWithBonus();
                pricePopUpElement.Show(buyCosts, instant);
                //progressContainer.gameObject.SetActive(false);
            }
            else
            {
                if (!pricePopUpElement.isVisible)
                {
                    return;
                }

                pricePopUpElement.Hide(instant);
                //progressContainer.gameObject.SetActive(true);
            }
        }

        private void CollectNodesHandler()
        {
            collectNodeElement.Hide();
            EventCollectNodes?.Invoke(_generatorData);
            UpdateUI();
        }

        private void InfoHandler()
        {
            EventInfoClick?.Invoke(_generatorData);
        }

        private void CardUpgradeReadyHandler()
        {
            EventInfoClick?.Invoke(_generatorData);
        }

        private void GenerateProgressHandler(string aGeneratorId, float aProgress, float secondsLeft)
        {
            if (aGeneratorId != generatorId)
            {
                return;
            }

            //Debug.Log($"GEnerateProgress: id = {generatorId} aProgress = {aProgress} secondsLeft = {secondsLeft}");
            generateProgress.fillAmount = aProgress;
            UpdateProgressText(secondsLeft);
        }

        private void StartGenerateHandler(string aGeneratorId)
        {
            if (aGeneratorId != generatorId)
            {
                return;
            }

            UpdateGeneratorProgressBar();
            generateProgress.fillAmount = 0f;
            _isGenerating = true;
        }

        private void GenerateCompleteHandler(string aGeneratorId)
        {
            if (aGeneratorId != generatorId)
            {
                return;
            }

            EventGenerateComplete?.Invoke(_generatorData);
            generateProgress.fillAmount = 0f;
            _isGenerating = false;
            ChangeGenerateBackSprite(false);
            UpdateGenerateButtonState();
        }

        private void ShowBattleText(EBigInteger count)
        {
            _flyingLabelController.Show(resourcesProgressBar.transform, Vector3.zero, $"+{count.ToRoundedString()}", "collect");
        }

        private void CardCollectedHandler()
        {
            _autoGenerate = _generatorData.isAutoGenerate;
            if (_autoGenerate)
            {
                generatorBackgroundImage.sprite = _buttonSprites[0];
                //StartGenerate();
            }

            ShowCardUpgradeButton(_generatorData.CanUpgradeCard());
        }

        private void CardUpgradeHandler()
        {
            //
        }

        #endregion Event Handlers
    }
}