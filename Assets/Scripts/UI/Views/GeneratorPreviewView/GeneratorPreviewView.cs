using System;
using System.Linq;
using System.Numerics;
using I2.Loc;
using TMPro;
using TopCore;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class GeneratorPreviewView : UIView
    {
        private static readonly int _grayscalePropID = Shader.PropertyToID("_EffectAmount");

        #region Events

        public event Action EventClose;
        public event Action EventUpgrade;

        #endregion Events

        #region Public Variables

        public Button buttonClose;
        public Button buttonHide;
        public Button buttonUpgrade;
        public SlidePanelElement slidePanel;

        [Header("Costs")]
        public RectTransform costContainer;
        public CostElement costElementPrefab;

        [Header("Bonuses")]
        public RectTransform bonusesContainer;
        public GameObject emptyBonuses;
        public BonusElement bonusElementPrefab;

        [Header("Hamster")]
        public TMP_Text hamsterNameText;
        public TMP_Text hamsterLevelText;
        public Image hamsterIcon;
        public IndustryElement industryElementPrefab;
        public RectTransform industryContainer;
        public ProgressBarUI cardsProgressBar;
        public GameObject upgradeLockedPanel;
        public TMP_Text upgradeButtonText;
        public Color hasMoneyColor = Color.white;
        public Color noMoneyColor = Color.red;
        public float lockedAlpha = 0.5f;

        [Header("Common")]
        public TMP_Text generatorNameText;
        public TMP_Text produceText;
        public TMP_Text autoBonusText;
        public Image produceIcon;
        public Image autoBonusIcon;
        public string produceTextFormat = "{0} {1}";
        public GameObject maxLevelPanel;

        #endregion Public Variables

        #region Private Variables

        private SpriteLibrary _spriteLibrary;

        #endregion Private Variables

        #region Public Methods

        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
            slidePanel.Show(instant);
            RefreshPanels();
        }

        private async void RefreshPanels()
        {
            await UniTaskEx.Delay(0.05f, this);
            costContainer.gameObject.SetActive(false);
            await UniTaskEx.DelayFrame(1, this);
            costContainer.gameObject.SetActive(true);
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            slidePanel.Hide(instant);
        }

        public void PrepareView(GeneratorData generatorData, CardData[] bonuses)
        {
            if (!_spriteLibrary)
            {
                _spriteLibrary = Settings.Get<SpriteLibrary>();
            }

            string resourceName = GameWallet.GetCurrencyTitle(generatorData.generateResourceName);

            var cardData = generatorData.card;
            if (!cardData)
            {
                throw new NullReferenceException($"Card for generator {generatorData.id} not found");
            }

            generatorNameText.text = generatorData.title;
            produceIcon.sprite = cardData.GetResourceSprite();
            autoBonusIcon.sprite = produceIcon.sprite;
            produceText.text = string.Format(produceTextFormat, ScriptLocalization.Labels.Produces, resourceName);

            hamsterNameText.text = cardData.title;
            hamsterIcon.sprite = cardData.icon;
            hamsterLevelText.text = cardData.isCollected ? $"{ScriptLocalization.Labels.Level}: {cardData.cardLevel}" : ScriptLocalization.Labels.Locked;
            hamsterLevelText.color = cardData.isCollected ? Color.white : Color.white.GetChangedAlpha(0.5f);
            int cardsCount = cardData.cardCopies;
            if (cardsCount < 0)
            {
                cardsCount = 0;
            }

            cardsProgressBar.SetValue(cardsCount, cardData.cardsCopiesForNextLevel);
            string autoText = GameWallet.GetCurrencyTitle(cardData.resource);
            autoBonusText.text = $"{ScriptLocalization.Bonuses.Auto} {autoText}";
            maxLevelPanel.SetActive(cardData.isMaxLevel);
            cardsProgressBar.gameObject.SetActive(!cardData.isMaxLevel);
            SpawnCosts(generatorData.GetCostsWithBonus());
            SpawnBonuses(bonuses);
            UpdateUpgradeButton(cardData);
            SpanwIndystryInfo(cardData);
            UpdateLockedState(cardData);
        }

        private void UpdateLockedState(CardData cardData)
        {
            if (cardData.isCollected)
            {
                SetIconGrayscale(false);
                hamsterIcon.SetAlpha(1f);
                cardsProgressBar.LockBar(false);
            }
            else
            {
                SetIconGrayscale(true);
                hamsterIcon.SetAlpha(lockedAlpha);
                cardsProgressBar.LockBar(true);
            }
        }

        private void SetIconGrayscale(bool value)
        {
            var mat = Instantiate(hamsterIcon.material);
            mat.SetFloat(_grayscalePropID, value ? 1f : 0f);
            hamsterIcon.material = mat;
        }

        private void SpawnCosts(GeneratorData.GeneratorCost[] costs)
        {
            costContainer.DestroyChildren();
            foreach (var cost in costs)
            {
                var costElement = Instantiate(costElementPrefab, costContainer);
                costElement.Init(cost.currency, cost.cost);
            }
        }

        private void SpawnBonuses(CardData[] cardsData)
        {
            bonusesContainer.DestroyChildren();

            foreach (var cardData in cardsData)
            {
                foreach (var bonus in cardData.upgradeData.upgradeParams)
                {
                    var upgradeData = cardData.upgradeData;

                    if (bonus.name == CardBonusType.Auto)
                    {
                        continue;
                    }

                    var bonusElement = Instantiate(bonusElementPrefab, bonusesContainer);
                    var icon = _spriteLibrary.GetBonusSpriteData(bonus.name).sprite;
                    string bonusName = LocWrapper.GetTranslation($"Bonuses/{bonus.name}");

                    string count = "";

                    switch (bonus.valueType)
                    {
                        case UpgradeValueType.Int:
                            count = $"{bonusName}:<br><b>X{upgradeData.GetValue<int>(bonus.name)}</b>";
                            break;

                        case UpgradeValueType.Float:
                            count = $"{bonusName}:<br><b>{upgradeData.GetValue<float>(bonus.name)}%</b>";
                            break;
                    }

                    bonusElement.Init(icon, count);
                }
            }
            emptyBonuses.SetActive(cardsData.Length == 0);
        }

        private void UpdateUpgradeButton(CardData cardData)
        {
            bool canUpgrade = cardData.CanUpgrade();
            upgradeLockedPanel.SetActive(!canUpgrade);
            buttonUpgrade.gameObject.SetActive(canUpgrade);

            if (canUpgrade)
            {
                int nodeIconIndex = GameWallet.GetCurrencyIconIndex(CurrencyNameEnum.Node);
                bool hasMoney = GameWallet.HasCurrency(CurrencyNameEnum.Node, cardData.nextCostNodes);
                var color = hasMoney ? hasMoneyColor : noMoneyColor;
                upgradeButtonText.text = cardData.nextCostNodes == BigInteger.Zero
                                             ? $"{ScriptLocalization.Buttons.FreeUpgrade}"
                                             : $"{ScriptLocalization.Labels.Upgrade}: <sprite={nodeIconIndex}><color=#{color.ToHex()}> {cardData.nextCostNodes}</color>";
                buttonUpgrade.interactable = hasMoney;
            }
        }

        private void SpanwIndystryInfo(CardData cardData)
        {
            industryContainer.DestroyChildren();
            //Industry
            var industryElement = Instantiate(industryElementPrefab, industryContainer);
            var industryIcon = GameWallet.GetCurrencyIcon(cardData.industry.industryCurrency);
            string industryName = GameWallet.GetCurrencyTitle(cardData.industry.industryCurrency);
            industryElement.Init(industryIcon, industryName, false);

            //Speed Bonus
            if (cardData.upgradeData.upgradeParams.All(p => p.name != CardBonusType.GenerationSpeed))
            {
                return;
            }

            var bonusIcon = _spriteLibrary.GetBonusSpriteData(CardBonusType.GenerationSpeed).sprite;
            int speedValue = cardData.upgradeData.GetValue<int>(CardBonusType.GenerationSpeed);
            string bonusText = $"x{speedValue}";
            industryElement = Instantiate(industryElementPrefab, industryContainer);
            industryElement.Init(bonusIcon, bonusText, !cardData.isCollected);
            RefreshContainer(industryContainer);
        }

        private async void RefreshContainer(RectTransform rTransform)
        {
            rTransform.gameObject.SetActive(false);
            await UniTaskEx.DelayFrame(1, this);
            rTransform.gameObject.SetActive(true);
            await UniTaskEx.DelayFrame(1, this);
            rTransform.gameObject.SetActive(false);
            await UniTaskEx.DelayFrame(1, this);
            rTransform.gameObject.SetActive(true);
        }

        public void UpdateCardData(CardData cardData, CardData[] bonuses)
        {
            hamsterLevelText.text = $"{ScriptLocalization.Labels.Level}: {cardData.cardLevel}";
            cardsProgressBar.SetValue(cardData.cardCopies, cardData.cardsCopiesForNextLevel);
            SpawnBonuses(bonuses);
            UpdateUpgradeButton(cardData);
            maxLevelPanel.SetActive(cardData.isMaxLevel);
            cardsProgressBar.gameObject.SetActive(!cardData.isMaxLevel);
        }

        #endregion Public Methods

        #region Private Methods

        private void AddHandlers()
        {
            buttonClose.onClick.AddListener(EventCloseHandler);
            buttonHide.onClick.AddListener(EventCloseHandler);
            buttonUpgrade.onClick.AddListener(EventUpgradeHandler);
        }

        private void RemoveHandlers()
        {
            buttonClose.onClick.RemoveListener(EventCloseHandler);
            buttonHide.onClick.RemoveListener(EventCloseHandler);
            buttonUpgrade.onClick.RemoveListener(EventUpgradeHandler);
        }

        #endregion Private Methods

        #region Event Handlers

        private void EventCloseHandler()
        {
            EventClose?.Invoke();
        }

        private void EventUpgradeHandler()
        {
            EventUpgrade?.Invoke();
        }

        #endregion Event Handlers
    }
}