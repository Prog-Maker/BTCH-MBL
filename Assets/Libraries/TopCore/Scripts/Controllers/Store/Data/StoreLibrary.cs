using System;
using System.Collections.Generic;
using System.Linq;
using TopCore;
using UnityEngine;

namespace TopCore.Store
{
    [CreateAssetMenu(menuName = "Data/TopCore/Store/StoreLibrary")]
    public class StoreLibrary : SaveableScriptable
    {
        #region Inner Classes

        [Serializable]
        public class ResourceCategory
        {
            public StoreCurrencyNameEnum currencyName;
            public string[] categories;
            public StoreCategory[] storeCategories;
        }

        #endregion Inner Classes

        private const string NO_ADS_PRODUCT_NAME = "dats.games.airdefence3d.noads";
        public event Action EventOffersStateChanged;
        public StoreData[] stores;

        [Header("Settings")]
        public StoreProductPriceFormat[] priceFormats;
        public ResourceCategory[] resourceCategories;

        [NonSerialized] [SaveableField("purchased_items")] private readonly List<string> _purchasedProducts = new();
        [NonSerialized] [SaveableField("last_show_offers_time")] private long _lastShowOffersTime;
        public float offerChangeInterval = 1f;
        [Tooltip("Cooldown in hours")] public int mainScreenOffersCooldown = 8;

        public StoreCategory[] GetActiveStoreCategories()
        {
            var storeCategories = GetActiveStore().categories.ToList();
            var offers = GetActiveOffers();
            foreach (var category in storeCategories)
            {
                if (category.isActiveOffers) //Категория с офферами
                {
                    category.products = offers;
                }
            }

            return storeCategories.ToArray();
        }

        public StoreCategory[] GetResourcesCategories(StoreCurrencyNameEnum resource)
        {
            var resourceCategory = resourceCategories.FirstOrDefault(r => r.currencyName == resource);
            return resourceCategory == null
                       ? throw new NullReferenceException($"resource {resource} not found in resourceCategories (StoreLibrary)")
                       : resourceCategory.storeCategories.ToArray();
        }

        public string GetPriceFormat(StoreCurrencyNameEnum priceType)
        {
            var priceFormat = priceFormats.FirstOrDefault(p => p.priceType == priceType);
            if (priceFormat == null)
            {
                throw new NullReferenceException($"Price format for {priceType} not found.");
            }

            return priceFormat.needTranslate ? LocWrapper.GetTranslation(priceFormat.format) : priceFormat.format;
        }

        public StoreProductData GetItemByProductId(string productId)
        {
            var store = GetActiveStore();
            var productData = store.categories.Select(storeCategory => storeCategory.products.FirstOrDefault(i => i.purchaseSource == PurchaseSourceEnum.InAppStore && i.inAppProduct.productId == productId))
                                   .FirstOrDefault(storeItem => storeItem != null);
            if (!productData)
            {
                productData = store.offers.FirstOrDefault(i => i.inAppProduct.productId == productId);
            }

            return productData;
        }

        public StoreProductData GetProductById(string itemId)
        {
            var store = GetActiveStore();
            var productData = store.categories.Select(storeCategory => storeCategory.products.FirstOrDefault(i => i.storeProductId == itemId))
                                   .FirstOrDefault(storeItem => storeItem != null);
            if (!productData)
            {
                productData = store.offers.FirstOrDefault(i => i.storeProductId == itemId);
            }

            return productData;
        }

        public StoreProductData GetOfferProductById(string itemId)
        {
            return GetActiveStore().offers.FirstOrDefault(o => o.storeProductId == itemId);
        }

        public StoreProductData GetNoAdsItem()
        {
            var storeCategories = GetActiveStoreCategories();
            return storeCategories.Select(storeCategory => storeCategory.products.FirstOrDefault(i => i.inAppProduct.productId == NO_ADS_PRODUCT_NAME))
                                  .FirstOrDefault(storeItem => storeItem != null);
        }

        public void RemoveFromStore(StoreProductData storeProduct)
        {
            if (_purchasedProducts.Contains(storeProduct.storeProductId))
            {
                return;
            }

            _purchasedProducts.Add(storeProduct.storeProductId);
            Save();
        }

        public bool IsAvailable(StoreProductData storeProduct)
        {
            return !_purchasedProducts.Contains(storeProduct.storeProductId);
        }

        public string GetTabTitle(string tabId)
        {
            return GetActiveStore().GetTabTitle(tabId);
        }

        private StoreData GetActiveStore()
        {
            string activeStoreId = stores[0].storeId; //VoodooRemote ??
            var store = stores.FirstOrDefault(s => s.storeId == activeStoreId);
            return !store
                       ? throw new NullReferenceException($"Can't find store with id {activeStoreId} in StoreLibrary")
                       : store;
        }

        public StoreProductData[] GetActiveOffers()
        {
            var offers = GetActiveStore().offers.Where(o => o.isOffer && o.offerData.showInOfferBox && o.IsOfferActive() && IsAvailable(o)).ToArray();
            foreach (var offer in offers)
            {
                offer.TryStartFakeTimer();
            }

            return offers;
        }

        public StoreProductData[] GetOnStartOffers(int count)
        {
            var offers = GetActiveStore().offers.Where(o => o.isOffer && o.offerData.showInOfferBox && IsAvailable(o) && o.IsOfferActive()).ToList();

            StoreProductData[] activeOffers;

            var offersToShow = new List<StoreProductData>();
            if (offers.Count < count)
            {
                activeOffers = offers.ToArray();
            }
            else
            {
                for (int i = 0; i < count; i++)
                {
                    var offer = offers.GetRandom();
                    offersToShow.Add(offer);
                    offers.Remove(offer);
                }

                activeOffers = offersToShow.ToArray();
            }

            foreach (var activeOffer in activeOffers)
            {
                activeOffer.TryStartFakeTimer();
            }

            return activeOffers;
        }

        public StoreProductData[] GetOffersToShow(OfferCheckPlaceName checkPlace)
        {
            var offers = GetActiveStore().offers.Where(o => o.isOffer && IsAvailable(o) && o.IsNeedShowOfferPopUp(checkPlace)).ToArray();
            foreach (var offer in offers)
            {
                offer.TryStartFakeTimer();
            }

            return offers;
        }

        public void UpdateOffersState(OfferCheckPlaceName offerCheckPlace)
        {
            bool offersStateChanged = false;
            var store = GetActiveStore();
            foreach (var offer in store.offers)
            {
                bool oldState = offer.IsOfferActive();

                offer.TryActivate(offerCheckPlace);
                offer.TryDeactivate(offerCheckPlace);

                if (!offersStateChanged && oldState != offer.IsOfferActive())
                {
                    offersStateChanged = true;
                }
            }

            if (offersStateChanged)
            {
                EventOffersStateChanged?.Invoke();
            }
        }

        public bool NeedShowOffersOnMainScreen()
        {
            var lastTime = DateTime.FromBinary(_lastShowOffersTime);
            return lastTime.AddHours(mainScreenOffersCooldown) < DateTime.UtcNow;
        }

        public void SetOfferShown()
        {
            _lastShowOffersTime = DateTime.UtcNow.ToBinary();
            Save();
        }

        public List<string> GetPurchasedProducts()
        {
            return _purchasedProducts;
        }
    }

    public enum PurchaseSourceEnum
    {
        Game = 0,
        InAppStore = 1
    }

    public enum StoreCurrencyNameEnum
    {
        None = 0,
        Currency = 1,
        Ad = 3,
        Free = 4
    }

    [Serializable]
    public class StoreProductPriceFormat
    {
        public StoreCurrencyNameEnum priceType;
        public string format;
        public bool needTranslate;
    }
}