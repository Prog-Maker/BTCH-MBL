using System;
using System.Linq;
using Anthill.Inject;
using TopCore;
using TopCore.IAP;
using TopCore.Store;
using TopCore.UI;
using UnityEngine;

namespace StandaloneHumster
{
    public class GameIapManager : MonoBehaviour
    {
        public bool isSubscribed
        {
            get
            {
                if (_isSubscribed == null)
                {
                    if (!SimplePurchase.isReady)
                    {
                        return false;
                    }
                    _isSubscribed = SimplePurchase.IsSubscribedTo(_instance.subscriptionProductId);
                }
                return _isSubscribed == true;
            }
        }
        public string subscriptionProductId;
        [Inject] private CameraController _cameraController;
        private StoreLibrary _storeLibrary;

        private Action<bool> _onBuyCompleteHandler;
        private bool _isRestore;
        private bool _showClaimAnimation;
        private static bool? _isSubscribed;
        private static GameIapManager _instance;
        private void Awake()
        {
            this.InjectMono();
            _instance = this;
            _storeLibrary = Settings.Get<StoreLibrary>();
        }

        public void BuyProduct(string productId, bool showClaimAnimation, Action<bool> callback = null)
        {
#if UNITY_EDITOR
            callback?.Invoke(true);
#endif
            _onBuyCompleteHandler = callback;
            _showClaimAnimation = showClaimAnimation;
            _isRestore = false;
            SimplePurchase.BuyProduct(productId, OnBuySuccess, OnBuyError);
        }

        public void RestoreProduct(string productId, Action<bool> callback = null)
        {
            _onBuyCompleteHandler = callback;
            _isRestore = true;
            SimplePurchase.BuyProduct(productId, OnBuySuccess, OnBuyError);
        }

        public bool BuyInIngameStore(StoreProductData storeProduct)
        {
            bool success = false;
            switch (storeProduct.gameProduct.priceType)
            {
                case StoreCurrencyNameEnum.None:
                    break;

                case StoreCurrencyNameEnum.Currency:
                    success = BuyWithCurrency(storeProduct);
                    break;

                case StoreCurrencyNameEnum.Ad:
                    success = BuyWithAd(storeProduct);
                    break;

                case StoreCurrencyNameEnum.Free:
                    success = CollectFreeReward(storeProduct);
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return success;
        }

        public static string GetLocalizedProductPrice(string productId)
        {
            var product = SimplePurchase.GetProduct(productId);
            return product == null
                       ? "0.01" //throw new NullReferenceException($"Product {productId} not found in SimplePurchase list")
                       : product.priceLable;
        }

        public static bool IsSubscribed()
        {
//#if UNITY_EDITOR
//            return true;
//#endif
            if (_instance == null)
            {
                Debug.LogWarning($"IsSubscribed: _instance is null");
                return false;
            }
            return _instance.isSubscribed;
        }

        public SubscriptionInfo GetSubscriptionInfo()
        {
            return SimplePurchase.GetSubscriptionInfo(subscriptionProductId);
        }

        public void Unsubscribe()
        {
#if UNITY_IOS
            string url = "https://apps.apple.com/account/subscriptions";
#elif UNITY_ANDROID
            string url = "https://support.google.com/googleplay/answer/7018481?hl=en&co=GENIE.Platform%3DAndroid";
#else
            string url = string.Empty;
#endif
            Application.OpenURL(url);
        }

        public void SetDebugSubscribed(bool isVip)
        {
            _isSubscribed = isVip;
        }

        public static bool IsSubscriptionProduct(string productId)
        {
            return _instance.subscriptionProductId == productId;
        }

        #region Private Methods

        private StoreProductData GetStoreProductData(string productId)
        {
            string productName = SimplePurchase.GetProductNameByProductID(productId);
            return _storeLibrary.GetItemByProductId(productName);
        }

        private void ClaimInAppItem(StoreProductData storeProduct)
        {
            //Debug.Log($"StoreController: ClaimInAppItem storeProduct = {storeProduct.name}");
            foreach (var contentItem in storeProduct.content.items)
            {
                switch (contentItem.contentType)
                {
                    case ProductContentTypeEnum.None:
                        break;

                    case ProductContentTypeEnum.Chest:
                        ClaimChest(contentItem.chestData);
                        break;

                    case ProductContentTypeEnum.Currency:
                        ClaimCurrency(storeProduct.storeProductId, contentItem.currencyName, contentItem.GetAmount(), contentItem.flyingItemsCount);
                        break;

                    case ProductContentTypeEnum.RemoveAd:
                        ClaimRemoveAd();
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            if (storeProduct.isOffer)
            {
                storeProduct.DeactivateOffer();
            }

            //bool skipRemoveItem = !isBuyInProcess || _activeView == null;
            //if (!skipRemoveItem && !_storeLibrary.IsAvailable(storeProduct))
            //{
            //    _view.RemoveItem(storeProduct.storeProductId);
            //}

            //lastPurchasedProductId = storeProduct.storeProductId;
        }

        private bool BuyWithAd(StoreProductData storeProduct)
        {
            Debug.Log($"BuyWithAd: isSubscribed = {isSubscribed}");
            if (isSubscribed)
            {
                CollectFreeReward(storeProduct);
                return true;
            }

            if (!AdWrapper.rewarded.IsReady)
            {
                Debug.Log($"Buy with ad AdWrapper.rewarded.IsReady = {AdWrapper.rewarded.IsReady}");
                //#if UNITY_EDITOR
                //                CollectFreeReward(storeProduct);
                //#endif
                return false;
            }

            bool isRewarded = false;

            AdWrapper.rewarded.ClearCallbacks()
                     .OnSuccess(() => { isRewarded = true; })
                     .OnClosed(() =>
                     {
                         if (isRewarded)
                         {
                             CollectFreeReward(storeProduct);
                         }
                     })
                     .Show("BuyWithAds");

            return true;
        }

        private bool BuyWithCurrency(StoreProductData storeProduct)
        {
            var price = storeProduct.gameProduct.GetPrice();
            if (!GameWallet.HasCurrency(storeProduct.gameProduct.currency, price))
            {
                return false;
            }

            GameWallet.ChangeBalance(storeProduct.gameProduct.currency, -price);
            CollectFreeReward(storeProduct);
            return true;
        }

        private bool CollectFreeReward(StoreProductData storeProduct)
        {
            if (storeProduct.productProperties.Any(p => p.propertyName == StoreProductPropertyNameEnum.ClaimCount))
            {
                if (storeProduct.claimCountLeft == 0)
                {
                    return false;
                }

                storeProduct.Claim();
                storeProduct.StartTimer();
            }
            else
            {
                storeProduct.StartTimer();
            }

            foreach (var item in storeProduct.content.items)
            {
                switch (item.contentType)
                {
                    case ProductContentTypeEnum.Chest:
                        var chestData = storeProduct.content.items.FirstOrDefault(i => i.contentType == ProductContentTypeEnum.Chest)?.chestData;
                        if (chestData == null)
                        {
                            throw new Exception($"Chest not found in storeProduct {storeProduct.storeProductId}");
                        }

                        ClaimChest(chestData);
                        //_view.UpdateItem(storeProduct);
                        //ClaimMoney(storeProduct.storeProductId, item.amount, item.flyingItemsCount);
                        break;

                    case ProductContentTypeEnum.Currency:
                        ClaimCurrency(storeProduct.storeProductId, item.currencyName, item.GetAmount(), item.flyingItemsCount);
                        break;

                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            return true;
        }

        private void ClaimChest(ChestData chestData)
        {
            Menu.Get<ChestController>().SetChest(chestData).Show();
        }

        private void ClaimCurrency(string itemId, CurrencyNameEnum currencyName, EBigInteger amount, int flyingItemsCount)
        {
            if (!_showClaimAnimation)
            {
                GameWallet.ChangeBalance(currencyName, amount);
                return;
            }

            CollectCurrency(currencyName, itemId, amount, flyingItemsCount);
        }

        private void ClaimRemoveAd()
        {
            ///
        }

        private void CollectCurrency(CurrencyNameEnum currencyName, string itemId, EBigInteger amount, int flyingItemsCount)
        {
            //var startPos = _cameraController.uiCamera.WorldToScreenPoint(_activeView.GetItemPosition(itemId, currencyName));
            ////int denomination = currencyName == CurrencyNameEnum.Money ? MONEY_DENOMINATION_CONTROL : GOLD_DENOMINATION;

            //int coinsCount = UnityEngine.Random.Range(3, 8);
            GameWallet.ChangeBalance(currencyName, amount);
            //RefreshItems();
            //GameWallet.CollectCurrency(currencyName, amount, coinsCount, startPos, () => RefreshItems());
            //switch (currencyType)
            //{
            //    case CurrencyNameEnum.None:
            //        break;

            //    case CurrencyNameEnum.Money:
            //        GameWallet.CollectCurrency(CurrencyNameEnum.Money, amount, coinsCount, startPos, () => RefreshItems());
            //        break;

            //    case CurrencyNameEnum.Gems:
            //        GameWallet.CollectCurrency(CurrencyNameEnum.Gems, amount, coinsCount, startPos, () => RefreshItems());
            //        break;

            //    default:
            //        throw new ArgumentOutOfRangeException(nameof(currencyType), currencyType, null);
            //}
        }

        #endregion Private Methods

        #region Event Handlers

        private void OnBuySuccess(ProductInfo productInfo)
        {
            //var storeController = Menu.Get<StoreController>();
            //if (!storeController.isInitialized)
            //{
            //    callback?.Invoke(false);
            //    return;
            //}

            var storeItem = GetStoreProductData(productInfo.productId);
            if (storeItem == null)
            {
                //storeController.isBuyInProcess = false;
                //storeController.CallPurchaseCompleteEvent(false);
                //callback?.Invoke(false);
                _onBuyCompleteHandler?.Invoke(false);
                _onBuyCompleteHandler = null;
                throw new NullReferenceException($"Store Item with productId {productInfo.productId} not found in StoreData");
            }

            if (_isRestore)
            {
                ClaimInAppItem(storeItem);
            }
            else
            {
                Menu.Get<LockScreenController>().Hide();
                ClaimInAppItem(storeItem);
                //storeController.ClaimInAppItem(storeItem);
                //storeController.SendAnalyticEvents(storeItem, productReceivedInfo);
            }

            if (storeItem.inAppProduct.canBuyOneTime)
            {
                _storeLibrary.RemoveFromStore(storeItem);
            }

            //if (storeController.isBuyInProcess)
            //{
            //    storeController.RefreshView();
            //}

            //storeController.isBuyInProcess = false;

            PlayerSpendingLogger.Log(SpentNameEnum.IapPurchase, Convert.ToInt32(productInfo.price));
            _isSubscribed = null;
            //storeController.CallPurchaseCompleteEvent(true);
            _onBuyCompleteHandler?.Invoke(true);
            _onBuyCompleteHandler = null;
        }

        private void OnBuyError(RequestError error)
        {
            Debug.Log($"IapPurchaseDelegateWithInfo: OnPurchaseFailure reason: {error.message}");
            Menu.Get<LockScreenController>().Hide();
            //var storeController = Menu.Get<StoreController>();
            //storeController.CallPurchaseCompleteEvent(false);
            _onBuyCompleteHandler?.Invoke(false);
            _onBuyCompleteHandler = null;
        }

        #endregion Event Handlers


    }
}