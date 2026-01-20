using DG.Tweening;
using System;
using TMPro;
using TopCore;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class CardElement : MonoBehaviour
    {
        #region Events
        public event Action <CardData, CardElement> EventCardClick;
        #endregion

        #region Public Variables
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI levelText;
        public TextMeshProUGUI copiesText;
        public TextMeshProUGUI rankText;

        public Image background;
        public Image decorStroke;
        public Image decorUpgrade;
        public Image maxLevelStroke;

        public Image hamsterIcon;
        public Image resourceIcon;
        public Image fillImage;
        public Image industryIcon;

        public GameObject progressBlock;
        public GameObject lockBlock;
        public GameObject upgradeBlock;
        public GameObject maxLevelBlock;
        public GameObject footer;

        public GameObject[] objectsToHide; 

        public Button button;
        #endregion

        #region Private Variables
        private bool _isLocked = true;
        private int _rankToUnlock;
        #endregion

        #region Getters

        public CardData cardData { get; private set; }

        #endregion

        #region Unity Calls
        private void Awake()
        {
            AddListeners();
        }

        private void OnDestroy()
        {
            RemoveListeners();
        }
        #endregion

        #region Public Methods
        public void InitCard(CardData aCardData, Action<CardData, CardElement> clickAction = null)
        {
            UpdateCard(aCardData);

            EventCardClick = clickAction;
        }

        public void UpdateCard(CardData aCardData)
        {
            cardData = aCardData;

            if (cardData.icon != null)
            {
                hamsterIcon.sprite = cardData.icon;
            }

            _rankToUnlock = cardData.rankToUnlock;
            if (string.IsNullOrEmpty(cardData.title))
            {
                throw new NullReferenceException($"Title for card data is null {cardData.id}");
            }

            int copies = cardData.cardCopies == -1 ? 0 : cardData.cardCopies;
            int level = cardData.cardsCount < 1 ? 0 : cardData.cardLevel;

            nameText.text = level > 0 ? $"{cardData.title.ToUpper()} | {level}" : cardData.title.ToUpper();


            //levelText.text = $"{level}";
            copiesText.SetText($"{copies} / {cardData.cardsCopiesForNextLevel}");

            SetBg(cardData.cardRarity);
            SetSprites();
            UpdateProgressBar();
            SetLockedState();
            SetUpgradeState();

            if (cardData.isMaxLevel)
            {
                maxLevelBlock.SetActive(true);
                decorStroke.enabled = false;
                maxLevelStroke.enabled = true;

                foreach (var obj in objectsToHide)
                {
                    obj.SetActive(false);
                }
            }
        }
        #endregion Public Methods

        #region Private Methods
        private void AddListeners()
        {
            button.onClick.AddListener(ClickHandler);
        }

        private void RemoveListeners()
        {
            button.onClick.RemoveListener(ClickHandler);
        }

        private void SetBg(CardRarity rarity)
        {
            var spriteLibrary = Settings.Get<SpriteLibrary>();

            if (spriteLibrary == null)
            {
                return;
            }

            var cardBgSpriteData = spriteLibrary.GetCardSpriteBgData(rarity);

            background.sprite = cardBgSpriteData.bg;
        }

        private void SetSprites()
        {
            resourceIcon.sprite = cardData.GetResourceSprite();
            industryIcon.sprite = cardData.GetIndustrySprite();

            if (cardData.cardType == CardType.AllIndustry)
            {
                resourceIcon.sprite = cardData.GetBonusSprite();
            }
        }

        private void SetUpgradeState()
        {
            if (_isLocked)
            {
                return;
            }

            bool isUpgardeState = cardData.CanUpgradeAndHasCurerncy();

            //background.enabled = !isUpgardeState;
            decorStroke.enabled = isUpgardeState;
            upgradeBlock.gameObject.SetActive(isUpgardeState);
            progressBlock.SetActive(!isUpgardeState);
            decorUpgrade.enabled = isUpgardeState;
        }

        private void UpdateProgressBar()
        {
            fillImage.fillAmount = cardData.copiesProgress;
        }

        private void SetLockedState()
        {
            int currentRank = Settings.Get<PlayerData>().rank;

            _isLocked = cardData.rankToUnlock > currentRank;

            rankText.text = $"{LocWrapper.GetTranslation("Labels/Rank").ToUpper()} {cardData.rankToUnlock}";

            lockBlock.SetActive(_isLocked);
            progressBlock.SetActive(!_isLocked);

            Material materialInstance = Instantiate(hamsterIcon.material);

            hamsterIcon.material = materialInstance;

            hamsterIcon.material.SetFloat(cardData.grayScaleID, cardData.greyScaleValue);
        }

        #endregion Private Methods

        #region Event Handlers
        private void ClickHandler()
        {
            EventCardClick?.Invoke(cardData, this);
        }
        #endregion Event Handlers
    }
}