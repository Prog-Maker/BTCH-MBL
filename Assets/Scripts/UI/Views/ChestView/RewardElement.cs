using TMPro;
using TopCore;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class RewardElement : MonoBehaviour
    {
        //public event Action <CardData> EventUpgradeClick;

        [Header("Cards")]
        public GameObject cardsPanel;
        public TMP_Text titleText;
        public TMP_Text copiesText;
        public TMP_Text cardsCountText;

        public Image background;
        public GameObject[] upgradeMarks;

        public Image cardIconImage;
        public Image resourceIcon;
        public Image industryIcon;
        public Image cardsProgressImage;

        public GameObject progressPanel;

        [Header("Resources")]
        public GameObject resourcePanel;
        public Image resourceIconImage;
        public TMP_Text resourceCountText;

        #region Unity Calls

        private void Awake()
        {
            AddListeners();
        }

        private void OnDestroy()
        {
            RemoveListeners();
        }

        #endregion Unity Calls

        #region Public Methods

        public void Init(CardData cardData, EBigInteger count)
        {
            resourcePanel.SetActive(false);
            cardsPanel.SetActive(true);

            var copies = cardData.cardCopies == -1 ? count : cardData.cardCopies + count;
            int level = cardData.cardsCount < 1 ? 1 : cardData.cardLevel;

            titleText.text = $"{cardData.title} | {level}";
            copiesText.SetText($"{copies} / {cardData.cardsCopiesForNextLevel}");
            cardsCountText.text = $"x{count}";
            if (cardData.icon)
            {
                cardIconImage.sprite = cardData.icon;
            }

            //Debug.Log($"RewardElement Init: cardData id = {cardData.id} cardRarity = {cardData.cardRarity}");
            SetBackground(cardData.cardRarity);
            SetSprites(cardData);
            UpdateProgressBar(cardData, count);
            SetUpgradeState(cardData, count);
        }

        public void Init(CurrencyNameEnum curency, EBigInteger count)
        {
            resourcePanel.SetActive(true);
            cardsPanel.SetActive(false);

            resourceIconImage.sprite = GameWallet.GetCurrencyIcon(curency);
            resourceCountText.text = $"x{count}";
        }

        #endregion Public Methods

        #region Private Methods

        private void AddListeners() { }

        private void RemoveListeners() { }

        private void SetBackground(CardRarity rarity)
        {
            var spriteLibrary = Settings.Get<SpriteLibrary>();
            var cardBgSpriteData = spriteLibrary.GetCardSpriteBgData(rarity);
            background.sprite = cardBgSpriteData.bg;
        }

        private void SetSprites(CardData cardData)
        {
            resourceIcon.sprite = cardData.GetResourceSprite();
            industryIcon.sprite = cardData.GetIndustrySprite();

            if (cardData.cardType == CardType.AllIndustry)
            {
                resourceIcon.sprite = cardData.GetBonusSprite();
            }
        }

        private void SetUpgradeState(CardData cardData, EBigInteger rewardCount)
        {
            bool isCanUpgrade = (cardData.cardCopies + rewardCount) >= cardData.cardsCopiesForNextLevel;

            //background.enabled = !isCanUpgrade;
            foreach (var upgradeMark in upgradeMarks)
            {
                upgradeMark.SetActive(isCanUpgrade);
            }

            progressPanel.SetActive(!isCanUpgrade);
        }

        private void UpdateProgressBar(CardData cardData, EBigInteger rewardCount)
        {
            var copies = cardData.cardCopies + rewardCount;
            int needCopies = cardData.cardsCopiesForNextLevel;
            if (needCopies == 0)
            {
                cardsProgressImage.fillAmount = 1f;
            }
            else
            {
                cardsProgressImage.fillAmount = copies.DivideAndToFloat(needCopies);
            }

        }

        #endregion Private Methods

        #region Event Handlers

        //

        #endregion Event Handlers
    }
}