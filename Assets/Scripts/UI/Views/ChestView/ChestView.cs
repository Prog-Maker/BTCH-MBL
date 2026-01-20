using System;
using DG.Tweening;
using I2.Loc;
using StandaloneHumster;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore.UI
{
    public class ChestView : UIView
    {
        public event Action EventClose;
        public event Action EventClaim;

        #region Public Variables

        public Button backButton;
        public Button closeButton;

        [Header("Chest")]
        public GameObject chestContainer;
        public Button claimButton;
        public TMP_Text claimButtonText;

        public TMP_Text titleText;
        public TMP_Text titleSmallText;
        public Image chestImage;
        public Image glowImage;

        [Header("Content")]
        public GameObject contentContainer;
        public AdvancedGrid rewardsContainer;
        public Button takeButton;
        public RewardElement rewardElementPrefab;
        public ScrollRect rewardsScroll;
        public TweenSettings animationMoveTween;

        public PromoCodeElement promoCodeElement;

        #endregion Public Variables

        private ChestLibrary _chestLibrary;

        public void Show(bool instant = false)
        {
            AddHandlers();
            ShowView(instant);
        }

        public void Hide(bool instant = false)
        {
            RemoveHandlers();
            HideView(instant);
        }

        public void UpdateView(ChestType chestType, ChestData.ChestReward[] chestRewards, bool needShowPromoCode, int rank)
        {
            if (!_chestLibrary)
            {
                _chestLibrary = Settings.Get<ChestLibrary>();
            }

            contentContainer.SetActive(false);
            chestContainer.SetActive(true);
            promoCodeElement.gameObject.SetActive(needShowPromoCode);
            UpdateChest(chestType);
            UpdateTitle(rank > 0, chestType, rank);
            SpawnRewards(chestRewards);
            //claimButton.interactable = !needShowPromoCode;
            backButton.interactable = !needShowPromoCode;
            claimButtonText.text = ScriptLocalization.Buttons.Claim;//needShowPromoCode ? ScriptLocalization.Labels.Loading : ScriptLocalization.Buttons.Claim;
            promoCodeElement.Init();
        }

        public void SetPromoCode(string code)
        {
            if (!promoCodeElement.gameObject.activeSelf)
            {
                return;
            }

            promoCodeElement.SetCode(code);
            //promoCodeElement.gameObject.SetActive(true);
            claimButton.interactable = true;
            claimButtonText.text = ScriptLocalization.Buttons.Claim;
        }

        private void UpdateChest(ChestType chestType)
        {
            chestImage.sprite = _chestLibrary.GetChestSprite(chestType);
            glowImage.sprite = _chestLibrary.GetChestGlowSprite(chestType);
        }

        private void UpdateTitle(bool rankUp, ChestType chestType, int rank)
        {
            if (rankUp)
            {
                titleText.text = ScriptLocalization.Labels.RankUp;
                titleSmallText.text = string.Format(ScriptLocalization.Labels.RankReached, rank);
            }
            else
            {
                titleText.text = LocWrapper.GetTranslation($"Chests/{chestType}");
                titleSmallText.text = string.Empty;
            }
        }

        private void ShowCardsAnimation()
        {
            rewardsScroll.horizontalNormalizedPosition = 1f;
            //((RectTransform)rewardsScroll.transform).RefreshHierarchySize();
            rewardsScroll.DOHorizontalNormalizedPos(0f, animationMoveTween.duration)
                         .SetEase(animationMoveTween.ease)
                         .SetDelay(animationMoveTween.delay);
        }

        #region Private Methods

        private void AddHandlers()
        {
            closeButton.onClick.AddListener(CloseHandler);
            claimButton.onClick.AddListener(ClaimHandler);
            backButton.onClick.AddListener(ClaimHandler);
            takeButton.onClick.AddListener(CloseHandler);
        }

        private void RemoveHandlers()
        {
            closeButton.onClick.RemoveListener(CloseHandler);
            claimButton.onClick.RemoveListener(ClaimHandler);
            backButton.onClick.RemoveListener(ClaimHandler);
            takeButton.onClick.RemoveListener(CloseHandler);
        }

        private async void SpawnRewards(ChestData.ChestReward[] rewards)
        {
            rewardsContainer.rectTransform.DestroyChildrenImmediate();
            foreach (var reward in rewards)
            {
                var rewardElement = Instantiate(rewardElementPrefab, rewardsContainer.rectTransform);
                if (reward.contentType == ChestData.ChestContentType.Card)
                {
                    rewardElement.Init(reward.card, reward.count);
                }
                else
                {
                    rewardElement.Init(reward.currency, reward.count);
                }
            }

            await UniTaskEx.DelayFrame(1, this);
            //Debug.Log($"SpawnRewards rewards.count = {rewards.Length} rewardsContainer childCount = {rewardsContainer.transform.childCount}");
            rewardsContainer.UpdateContent();
        }

        #endregion Private Methods

        #region Event Handlers

        private void CloseHandler()
        {
            EventClose?.Invoke();
        }

        private void ClaimHandler()
        {
            contentContainer.SetActive(true);
            chestContainer.SetActive(false);
            ShowCardsAnimation();
            EventClaim?.Invoke();
        }

        #endregion Event Handlers
    }
}