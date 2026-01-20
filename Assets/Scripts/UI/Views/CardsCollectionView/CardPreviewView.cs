using DG.Tweening;
using System;
using TMPro;
using TopCore;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class CardPreviewView : UIView
    {
        #region Events
        public event Action EventClose;
        public event Action EventUpgarde;
        #endregion

        #region Public Variables
        public TextMeshProUGUI nameText;
        public TextMeshProUGUI descriptionText;
        public TextMeshProUGUI levelNumberText;
        public TextMeshProUGUI shardsNumberText;
        public TextMeshProUGUI costText;
        public TextMeshProUGUI rankValueText;
        public TextMeshProUGUI industryText;

        public Button buttonClose;
        public Button buttonUpgrade;

        public Image resourceIcon;
        public Image hamsterIcon;
        public Image industryIcon;
        public Image progressBarFill;
        public Image glow;

        public Image upgradeButtonActiveBg;
        public Image upgradeButtonNotActiveBg;

        public Transform bonusesContainer;

        [FormerlySerializedAs("FooterInfo")] public GameObject footerInfo;
        [FormerlySerializedAs("FooterUpgrade")] public GameObject footerUpgrade;
        [FormerlySerializedAs("FooterLocked")] public GameObject footerLocked;
        [FormerlySerializedAs("FooterCollectMore")] public GameObject footerCollectMore;
        [FormerlySerializedAs("FooterMaxLevel")] public GameObject footerMaxLevel;

        public SlidePanelElement slidePanel;

        public BonusElement bonusElementPrefab;

        public GameObject upgardeBlock;
        public GameObject freeUpgradeBlock;

        public float alphaNormal = 1.0f;
        public float alphaLocked = 0.25f;

        #endregion

        #region Private Variables
        private CardData _cardData;
        private SpriteLibrary _spriteLibrary;
        #endregion

        #region Public Methods
        public CardPreviewView Show(bool instant = false)
        {
            _spriteLibrary ??= Settings.Get<SpriteLibrary>();
            AddHandlers();
            ShowView(instant);
            slidePanel.Show(instant);
            return this;
        }

        public CardPreviewView Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
            slidePanel.Hide(instant);
            return this;
        }

        public void InitCard(CardData cardData)
        {
            _cardData = cardData;

            var playerData = Settings.Get<PlayerData>();

            DOVirtual.DelayedCall(0.05f, () =>
            {
                SetTexts(cardData);

                SetIcons(cardData);

                SetBonuses(cardData);

                UpdateProgressBar(cardData);

                footerInfo.SetActive(true);
                footerUpgrade.SetActive(cardData.isCollected && cardData.CanUpgrade());
                footerLocked.SetActive(!cardData.isCollected && cardData.rankToUnlock > playerData.rank);


                bool showCollectMore = (cardData.isCollected && !cardData.CanUpgrade())
                                       || (!cardData.isCollected && cardData.rankToUnlock <= playerData.rank);


                footerCollectMore.SetActive(showCollectMore);
                footerMaxLevel.SetActive(false);

                levelNumberText.gameObject.SetActive(true);
                hamsterIcon.material.SetFloat(cardData.grayScaleID, cardData.greyScaleValue);
                Debug.Log($"InitCard: cardData.isMaxLevel = {cardData.isMaxLevel}");
                if (cardData.isMaxLevel)
                {
                    footerInfo.SetActive(false);
                    footerUpgrade.SetActive(false);
                    footerLocked.SetActive(false);
                    footerCollectMore.SetActive(false);
                    footerMaxLevel.SetActive(true);
                    return;
                }

                upgardeBlock.SetActive(cardData.nextCostNodes > 0);
                freeUpgradeBlock.SetActive(cardData.nextCostNodes < 1);

                SetButtonUpgradeState(cardData);
            }, false);
        }
        #endregion

        #region Private Methods 
        private void AddHandlers()
        {
            buttonClose.onClick.AddListener(EventCloseHandler);
            buttonUpgrade.onClick.AddListener(EventUpgradeHandler);
        }

        private void RemoveHandlers()
        {
            buttonClose.onClick.RemoveListener(EventCloseHandler);
            buttonUpgrade.onClick.RemoveListener(EventUpgradeHandler);
        }

        private void SetTexts(CardData cardData)
        {
            int copiesCount = cardData.cardCopies > 0 ? cardData.cardCopies : 0;
            string copies = $"{LocWrapper.GetTranslation("Labels/Cards")}: {copiesCount}/{cardData.cardsCopiesForNextLevel}";
            string level = $"{LocWrapper.GetTranslation("Labels/Level")}: {cardData.cardLevel}";
            int nodeIconIndex = GameWallet.GetCurrencyIconIndex(CurrencyNameEnum.Node);
            string costRP = cardData.isEnoughtNodes
                                ? $"{LocWrapper.GetTranslation("Labels/Upgrade")} <sprite={nodeIconIndex}> {cardData.nextCostNodes}"
                                : $"{LocWrapper.GetTranslation("Labels/Upgrade")} <sprite={nodeIconIndex}> <color=red>{cardData.nextCostNodes}</color>";

            nameText.text = cardData.title.ToUpper();
            descriptionText.text = cardData.description;
            levelNumberText.text = level;
            shardsNumberText.text = copies;
            costText.text = costRP;
            rankValueText.text = cardData.rankToUnlock.ToString();
            industryText.text = cardData.GetIndustryText(); 

            levelNumberText.SetAlpha(cardData.isCollected ? alphaNormal : alphaLocked);
        }

        private void SetIcons(CardData cardData)
        {
            resourceIcon.sprite = cardData.GetResourceTitleSprite();
            industryIcon.sprite = cardData.GetIndustrySprite();
            glow.sprite = cardData.GetGlowSprite();
            glow.color = cardData.GetRarityColor();

            if (_cardData.icon != null)
            {
                hamsterIcon.sprite = _cardData.icon;
            }
        }

        private void UpdateProgressBar(CardData cardData)
        {
            progressBarFill.fillAmount = cardData.copiesProgress;
        }

        private void SetBonuses(CardData cardData)
        {
            industryIcon.transform.parent.SetParent(bonusesContainer.parent);
            bonusesContainer.DestroyChildren();

            for (int i = 0; i < cardData.upgradeData.upgradeParams.Length; i++)
            {
                var bonus = cardData.upgradeData.upgradeParams[i];

                var upgradeData = cardData.upgradeData;

                if (bonus.name != CardBonusType.Auto)
                {
                    var bonusElement = Instantiate(bonusElementPrefab, bonusesContainer);
                    bonusElement.icon.sprite = _spriteLibrary.GetBonusSpriteData(bonus.name).sprite;

                    string bonusName = LocWrapper.GetTranslation($"Bonuses/{bonus.name}");

                    bonusElement.bonusCountText.text = GetBonusText(bonus, upgradeData, bonusName);
                }
            }
            industryIcon.transform.parent.SetParent(bonusesContainer);
        }

        private string GetBonusText(BaseUpgradeData<CardBonusType>.UpgradeParams bonus,
                                         BonusUpgradeData upgradeData,
                                         string bonusName)
        {
            string count = "";

            switch (bonus.valueType)
            {
                case UpgradeValueType.Int:
                    count = $"{bonusName}: X{upgradeData.GetValue<int>(bonus.name)}";
                    break;
                case UpgradeValueType.Float:
                    count = $"{bonusName}: {upgradeData.GetValue<float>(bonus.name)}%";
                    break;
            }

            return count;
        }

        private void SetButtonUpgradeState(CardData cardData)
        {
            buttonUpgrade.interactable = cardData.isCollected && cardData.isEnoughtNodes;

            upgradeButtonActiveBg.enabled = cardData.isCollected && cardData.isEnoughtNodes;
            upgradeButtonNotActiveBg.enabled = cardData.isCollected && !cardData.isEnoughtNodes;

            //costText.color = cardData.isEnoughtNodes ? Color.white : Color.red;
        }

        #endregion

        #region Event Handlers
        private void EventCloseHandler()
        {
            EventClose?.Invoke();
        }

        private void EventUpgradeHandler()
        {
            EventUpgarde?.Invoke();
        }
        #endregion
    }
}
