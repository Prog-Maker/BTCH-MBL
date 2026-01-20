using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Anthill.Core;
using Anthill.Inject;
using SimpleIAP;
using UnityEngine;

namespace DatsGames
{
    public class InAppWrapper : MonoBehaviour
    {
        public class Price
        {
            public Price(string currency, string currencyCode, float value)
            {
                this.currency = currency;
                this.currencyCode = currencyCode;
                this.value = value;
            }

            public string currency;
            public string currencyCode;
            public float value;
        }

        private bool _isInitializationInProcess;
        private bool _isPurchaseInProcess;

        private Action<ShopProductNames, bool> _onBought;
        private Action _onInitializeSucces;
        private Action _onInitializeFail;

        [Inject] public GameData GameData { get; set; }
        [Inject] public GameSettings GameSettings { get; set; }
        [Inject] public Economy Economy { get; set; }

        private void Awake()
        {
            Initialize();
        }

        private void Start()
        {
            AntInject.InjectMono(this);

        }

        private void InitializeResultCallback()
        {
            _isInitializationInProcess = false;
            Debug.Log("Sussecfully IAP initialization");
            _onInitializeSucces?.Invoke();
        }

        private void InitializationFailure(RequestError error)
        {
            _isInitializationInProcess = false;
            Debug.Log("Error occurred " + error.Message);
            _onInitializeFail?.Invoke();
        }

        private void OnRequestError(RequestError error)
        {
            Debug.Log("Error occurred " + error.Message);
        }

        private void RestorePurchase(string productName)
        {
            ShopProductNames shopProductName;

            if (!Enum.TryParse(productName, out shopProductName))
            {
                return;
            }

            shopProductName = GetMainProductIfDiscount(shopProductName);

            CheckBigBundle(shopProductName);

            if (!GameData.SavedData.purchasedProducts.Contains(shopProductName))
                GameData.SavedData.purchasedProducts.Add(shopProductName);


            var moneyOfferData = GameSettings.inAppSettings.moneysShopData.offersData.FirstOrDefault(o => o.shopProductName == shopProductName);

            if(moneyOfferData != null)
            {
                Economy.GiveMoney(moneyOfferData.reward, ItemType.IAP, "Restore Purchase");
            }

            DataLoadSave.Save(GameData.SavedData);
        }

        private ShopProductNames GetMainProductIfDiscount(ShopProductNames shopProductName)
        {
            if (GameSettings.inAppSettings.DiscountProducts.HasKey(shopProductName))
            {
                shopProductName = GameSettings.inAppSettings.DiscountProducts[shopProductName].mainShopProductName;
            }

            return shopProductName;
        }

        private void CheckBigBundle(ShopProductNames shopProductName)
        {
            if (shopProductName != ShopProductNames.BigBundle)
                return;

            AntEngine.Get<MainScenario>().Get<InAppProductSystem>().SaveBigBundleData();
        }

        public void Initialize()
        {
            _isInitializationInProcess = true;

            if (!SimplePurchase.IsReady)
            {
                SimplePurchase.EventReady += InitializeResultCallback;
                SimplePurchase.EventInitFailed += InitializationFailure;
                SimplePurchase.EventPurchase += OnProductRestore;
                SimplePurchase.Initialize();
            }
        }

        public void SetInitializeCallBack(Action onSuccess, Action onFail)
        {
            _onInitializeSucces = onSuccess;
            _onInitializeFail = onFail;
        }

        public bool IsInitialized()
        {
            bool isInitialized = SimplePurchase.IsReady && !_isInitializationInProcess;

            return isInitialized;
        }

        // Action<Func, isSuccess>
        public bool Buy(ShopProductNames productName, Action<ShopProductNames, bool> onBought)
        {
            if (!_isPurchaseInProcess)
            {
                _isPurchaseInProcess = true;

                _onBought = onBought;

                var trackID = string.Join(":",
                    TrackId.StartPurchase,
                    productName.ToString());

                var convertedProductName = productName.ToString();

                ProductDescription productDescription = SimplePurchase.GetDescriptionByProductName(convertedProductName);

                if (productDescription == null)
                {
                    _isPurchaseInProcess = false;
                    onBought?.Invoke(productName, false);
                    return false;
                }

                SimplePurchase.BuyProduct
                (
                    productID: productDescription.GetProductID(SimplePurchase.CurrentAdater),
                    OnSuccess: (purchase) =>
                    {
                        BoughtCallback(onBought, productName);
                    },
                    OnError: (error) =>
                    {
                        Debug.Log("Rustore error:" + error);
                        _isPurchaseInProcess = false;
                        onBought?.Invoke(productName, false);
                    }
                );

                return true;
            }

            _isPurchaseInProcess = false;
            onBought?.Invoke(productName, false);

            return false;
        }

        public Price GetPrice(ShopProductNames shopProductName)
        {
            if (!IsInitialized())
                return null;

            var productDescription = SimplePurchase.GetDescriptionByProductName(shopProductName.ToString());

            if (productDescription == null)
            {
                return null;
            }

            var product = SimplePurchase.GetProduct(productDescription.GetProductID(SimplePurchase.CurrentAdater));

            var stringPrice = product.PriceLable;
            stringPrice = stringPrice.Replace(',', '.');
            var priceNumbers = GetPriceValue(stringPrice);
            var currency = GetCurrencyValue(stringPrice);
            var currencyCode = product.Currency;
            var floatPrice = 0f;
            try
            {
                floatPrice = (float)Convert.ToDouble(priceNumbers, CultureInfo.InvariantCulture);
            }
            catch (Exception ex)
            {
                Debug.LogError(ex.Message + " check: " + stringPrice);
            }

            var price = new Price(currency, currencyCode, floatPrice);

            return price;
        }

        private void BoughtCallback(Action<ShopProductNames, bool> onBought, ShopProductNames productName)
        {
            _isPurchaseInProcess = false;
            BuyProduct(productName);
            Debug.Log($"{productName}: Purchase confirm success!");
            onBought?.Invoke(productName, true);
        }

        private void OnProductRestore(ProductInfo product)
        {
            RestorePurchase(SimplePurchase.GetDescriptionByProductID(product.ProductID).ProuductName);
            _isInitializationInProcess = false;
        }

        public void RestorePurchases()
        {
            SimplePurchase.RestorePurchases(ProductRestoredCallback, OnRequestError);
        }

        private void ProductRestoredCallback()
        {
            Debug.Log("Sussecfully IAP initialization");
            _onInitializeSucces?.Invoke();
        }

        private string GetPriceValue(string price)
        {
            string numbers = Regex.Replace(price, @"[^0-9.,]\.*", "");

            return numbers;
        }

        private string GetCurrencyValue(string price)
        {
            string currency = Regex.Replace(price, @"[0-9.,]", "");

            return currency;
        }

        public void BuyProduct(ShopProductNames productName)
        {
            var trackIDCheck = string.Join(":",
                "CheckPurchase",
                productName.ToString());

            var price = GetPrice(productName);
            var amount = (int) (price.value * 100);

            var trackID = string.Join(":",
                TrackId.EndPurchase,
                productName.ToString());

            //@Track
            //TinySauce.TrackCustomEvent(trackID);

            //BE CAREFUL WITH DISCOUNT PRODUCT! DISCOUNT PRODUCT SHOULD SAVE MAIN PRODUCT NAME

            switch (productName)
            {
                case ShopProductNames.TopCannon1:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.TopCannon1);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Cannons", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.TopShell1:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.TopShell1);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Shells", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.FuturePack:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.FuturePack);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Pack", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.NoAds:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.NoAds);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Other", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.DronePremium:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.DronePremium);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Other", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.MoneySmall:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.MoneyMiddle:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.MoneyBig:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.ShopGold1:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.ShopGold2:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.ShopGold3:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.ShopGold4:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.ShopGold5:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.ShopGold6:
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Money", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.BigBundle:
                    AntEngine.Get<MainScenario>().Get<InAppProductSystem>().SaveBigBundleData();
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Bundle", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.BigBundleDiscount:
                    AntEngine.Get<MainScenario>().Get<InAppProductSystem>().SaveBigBundleData();
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Bundle", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.TopCannon1Discount:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.TopCannon1);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Cannons", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.TopShell1Discount:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.TopShell1);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Shells", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.FuturePackDiscount:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.FuturePack);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Pack", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.DronePremiumDiscount:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.DronePremium);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Other", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.MsDangerPack:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.MsDangerPack);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Pack", productName.ToString(), "Offer");
                    break;

                case ShopProductNames.MsDangerPackDiscount:
                    GameData.SavedData.purchasedProducts.Add(ShopProductNames.MsDangerPack);
                    //TinySauce.OnIAPPurchase(price.currencyCode, amount, "Pack", productName.ToString(), "Offer");
                    break;

                default:
                    break;
            }

            DataLoadSave.Save(GameData.SavedData);
        }

        public void CheckPaidProducts()
        {
            SimplePurchase.CheckPaidProducts();
        }
    }
}
