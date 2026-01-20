using System;
using System.Linq;
using JetBrains.Annotations;
using NaughtyAttributes;
using StandaloneHumster;
using TopCore.UI;
using UnityEngine;
using UnityEngine.Serialization;

namespace TopCore.Store
{
    [CreateAssetMenu(menuName = "Data/TopCore/Store/StoreProductData")]
    public class StoreProductData : SaveableScriptable
    {
        private const string TITLE_TERM = "Store/ItemTitle{0}";
        private const string DESCRIPTION_TERM = "Store/ItemDescription{0}";
        public const string TIMER_NAME = "store_timer_{0}";

        public string storeProductId;
        public Sprite background;
        public Sprite icon;
        public string title => LocWrapper.GetTranslation(string.Format(TITLE_TERM, storeProductId)) ?? $"{string.Format(TITLE_TERM, storeProductId)}";
        public string description => LocWrapper.GetTranslation(string.Format(DESCRIPTION_TERM, storeProductId));

        public PurchaseSourceEnum purchaseSource;
        [ShowIf("purchaseSource", PurchaseSourceEnum.Game)] [AllowNesting] public StoreProductGame gameProduct;
        [ShowIf("purchaseSource", PurchaseSourceEnum.InAppStore)] [AllowNesting] public StoreProductInApp inAppProduct;

        public StoreProductProperty[] productProperties;
        public ProductContentData content;

        public bool overrideProductPrefab;
        [ShowIf("overrideProductPrefab")] [AllowNesting] public string productPrefab;
        public bool hideInResourceShop;
        public bool showViewOnClick;
        public bool isOffer;
        [ShowIf("isOffer")] public OfferData offerData;

        public int claimCountLeft => GetClaimCountLeft();
        public string timerName => string.Format(TIMER_NAME, storeProductId);


        [NonSerialized] [SaveableField("is_shown_after_add")] public bool isShownAfterAdd;
        [NonSerialized] [SaveableField("last_level_shown")] public int lastLevelShown;

        [NonSerialized] [SaveableField("is_offer_active")] private bool _isOfferActive;
        [NonSerialized] [SaveableField("claimed_count")] private int _claimedCount;
        [NonSerialized] [SaveableField("last_timer-loops_completed")] private int _lastTimerLoopsCompleted;


        public void Claim()
        {
            _claimedCount++;
            Save();
        }

        public void TryActivate(OfferCheckPlaceName offerCheckPlace)
        {
            if (_isOfferActive)
            {
                return;
            }

            _isOfferActive = isOffer && offerData.addCondition != null && offerData.addCondition.IsActive(offerCheckPlace, this);
            //Debug.Log($"StoreProductData: TryActivate name = {name}  _isOfferActive = {_isOfferActive} ");
            //if (offerData.addCondition != null)
            //{
            //    Debug.Log($"StoreProductData: TryActivate name = {name}  offerData.addCondition = {offerData.addCondition.name} isActive = {offerData.addCondition.IsActive(offerCheckPlace, this)}");
            //}
            Save();
        }

        public void TryDeactivate(OfferCheckPlaceName offerCheckPlace)
        {
            if (isOffer && offerData.removeCondition != null && offerData.removeCondition.IsActive(offerCheckPlace, this))
            {
                _isOfferActive = false;
                Save();
            }

            //Debug.Log($"StoreProductData: TryDeactivate name = {name}  _isOfferActive = {_isOfferActive}");
            //if (offerData.removeCondition != null)
            //{
            //    Debug.Log($"StoreProductData: TryDeactivate name = {name}  offerData.removeCondition = {offerData.removeCondition.name} isActive = {offerData.removeCondition.IsActive(offerCheckPlace, this)}");
            //}
        }

        public bool IsNeedShowOfferPopUp(OfferCheckPlaceName offerCheckPlace)
        {
            return isOffer && _isOfferActive && offerData.showCondition != null && offerData.showCondition.IsActive(offerCheckPlace, this);
        }

        public bool IsOfferActive()
        {
            return _isOfferActive;
        }

        public void DeactivateOffer()
        {
            _isOfferActive = false;
        }

        public void StartTimer()
        {
            if (!IsHaveTimer())
            {
                return;
            }

            if (!SaveableTimer.IsTimerActive(timerName))
            {
                bool isLooped = productProperties.Any(p => p.propertyName == StoreProductPropertyNameEnum.ClaimCount);
                //Debug.Log($"StoreProductData: StartTimer SaveableTimer.IsTimerActive(timerName) = {SaveableTimer.IsTimerActive(timerName)} isLooped = {isLooped}");
                SaveableTimer.StartTimer(timerName, GetTimerDuration() * 60, isLooped);
            }
        }

        public void StartTimer(int timerDurationInMinutes)
        {
            if (!IsHaveTimer())
            {
                return;
            }

            if (!SaveableTimer.IsTimerActive(timerName))
            {
                bool isLooped = productProperties.Any(p => p.propertyName == StoreProductPropertyNameEnum.ClaimCount);
                SaveableTimer.StartTimer(timerName, timerDurationInMinutes * 60, isLooped);
            }
        }

        public void TryStartFakeTimer()
        {
            if (productProperties.All(p => p.propertyName != StoreProductPropertyNameEnum.FakeTimer))
            {
                return;
            }

            if (!IsTimerActive())
            {
                StartTimer();
            }
        }

        public void StopTimer()
        {
            if (!IsHaveTimer())
            {
                return;
            }

            SaveableTimer.StopTimer(timerName);
        }

        public void TimerCompleted(int timerLoopsCompleted)
        {
            var productProperty = productProperties.FirstOrDefault(p => p.propertyName == StoreProductPropertyNameEnum.ClaimCount);
            if (productProperty == null)
            {
                return;
            }

            int diff = timerLoopsCompleted - _lastTimerLoopsCompleted;
            if (diff <= 0)
            {
                return;
            }

            _lastTimerLoopsCompleted = timerLoopsCompleted;
            _claimedCount -= diff;
            if (_claimedCount < 0)
            {
                _claimedCount = 0;
            }
            Debug.Log($"TimerCompleted: _claimedCount = {_claimedCount} diff = {diff} _lastTimerLoopsCompleted = {_lastTimerLoopsCompleted} timerLoopsCompleted = {timerLoopsCompleted}");
            if (_claimedCount == 0)
            {
                StopTimer();
                _lastTimerLoopsCompleted = 0;
            }
            Save();
            //Debug.Log($"TimerCompleted: id = {storeProductId} _claimedCount = {_claimedCount}");
            Menu.Get<StoreController>().UpdateItem(this);
        }
        public bool IsTimerCompleted()
        {
            return !IsHaveTimer() || !SaveableTimer.IsTimerActive(timerName);
        }

        public bool IsTimerActive()
        {
            return IsHaveTimer() && SaveableTimer.IsTimerActive(timerName);
        }

        public int GetTimerDuration()
        {
            var timerProperty = productProperties.FirstOrDefault(e => e.propertyName == StoreProductPropertyNameEnum.Timer);
            if (timerProperty != null)
            {
                return timerProperty.duration;
            }

            var fakeTimerProperty = productProperties.FirstOrDefault(e => e.propertyName == StoreProductPropertyNameEnum.FakeTimer);
            if (fakeTimerProperty != null)
            {
                return fakeTimerProperty.duration;
            }

            return 0;
        }

        public void SaveOfferData(bool aIsShownAfterAdd, int aLastLevelShown)
        {
            isShownAfterAdd = aIsShownAfterAdd;
            lastLevelShown = aLastLevelShown;
            Save();
        }

        #region Private Methods

        private bool IsHaveTimer()
        {
            return productProperties.FirstOrDefault(e => e.propertyName is StoreProductPropertyNameEnum.Timer or StoreProductPropertyNameEnum.FakeTimer) !=
                   null;
        }

        private int GetClaimCountLeft()
        {
            var productProperty = productProperties.FirstOrDefault(p => p.propertyName == StoreProductPropertyNameEnum.ClaimCount);
            if (productProperty == null)
            {
                return 0;
            }

            return productProperty.claimCount - _claimedCount;
        }

        #endregion Private Methods


    }

    #region Item Types

    [Serializable]
    public class StoreProductGame
    {
        public StoreCurrencyNameEnum priceType;
        [ShowIf(nameof(priceType), StoreCurrencyNameEnum.Currency)] [AllowNesting] public CurrencyNameEnum currency;
        [ShowIf(nameof(priceType), StoreCurrencyNameEnum.Currency)]  [AllowNesting] public StoreProductAmountCalc priceCalc;
        [ShowIf(nameof(priceType), StoreCurrencyNameEnum.Currency)]  [AllowNesting] public int price;

        public EBigInteger GetPrice()
        {
            if (priceCalc == null)
            {
                return price;
            }

            return priceCalc.GetCount();
        }
    }

    [Serializable]
    public class StoreProductInApp
    {
        public string productId;
        public bool hideIfPremium;
        public bool canBuyOneTime;
    }

    public enum AnalyticCurrency
    {
        Iap = 0,
        Money = 1,
        Gold = 2
    }

    #endregion Item Types

    #region Product Properties

    public enum StoreProductPropertyNameEnum
    {
        None = 0,
        Label = 1,
        Reward = 2,
        Timer = 3,
        DiscountPercent = 4,
        RemoveAds = 5,
        Price = 6,
        Title = 7,
        DiscountPrice = 8,
        FakeTimer = 9,
        ClaimCount = 10,
        ButtonAd = 11,
        ButtonClaim = 12,
    }

    [Serializable]
    public class StoreProductProperty
    {
        public StoreProductPropertyNameEnum propertyName;
        [ShowIf(nameof(isLabel))] [AllowNesting] public string labelText;
        [ShowIf(nameof(isLabel))] [AllowNesting] public bool needLocalizeLabelText;
        [Tooltip("Duration in minutes")] [ShowIf(nameof(isTimer))] [AllowNesting] public int duration;
        [ShowIf(nameof(isDiscount))] [AllowNesting] public int discountValue;
        [ShowIf(nameof(propertyName), StoreProductPropertyNameEnum.ClaimCount)] [AllowNesting] public int claimCount;

        [UsedImplicitly] private bool isLabel => propertyName == StoreProductPropertyNameEnum.Label;
        [UsedImplicitly] private bool isTimer => propertyName is StoreProductPropertyNameEnum.Timer or StoreProductPropertyNameEnum.FakeTimer;
        [UsedImplicitly] private bool isDiscount => propertyName is StoreProductPropertyNameEnum.DiscountPercent or StoreProductPropertyNameEnum.DiscountPrice;
    }

    #endregion Product Properties
}