using System;
using UnityEngine;
#if IAP_WRAPPER
#define USE_APPSFLYER_VALIDATOR

using UnityEngine.Purchasing.Extension;
using Unity.Services.Core;
using Unity.Services.Core.Environments;
#endif

#if USE_APPSFLYER_VALIDATOR
using AppsFlyerSDK;
using AFMiniJSON;
#endif

namespace TopCore
{
#if IAP_WRAPPER
    using UnityEngine.Purchasing;
#if UNITY_EDITOR

    using System.IO;
    using UnityEditor;

#endif
#endif

    /// <summary>
    ///     IAPWrapper v.1.0.3 | 18.01.2024
    ///     Враппер для IAP покупок
    /// </summary>
    /// History
    /// v.1.0.2 [01.02.2024] - пофиксил дефайн IAP_WRAPPER
    /// v.1.0.3 [08.02.2024] - пофиксил варнинги
    [AddComponentMenu("TopCore/IAP Wrapper")]
    public class IAPWrapper : MonoBehaviour
#if IAP_WRAPPER
                              , IDetailedStoreListener
#if USE_APPSFLYER_VALIDATOR
                              , IAppsFlyerValidateReceipt
#endif
#endif
    {
#if !UNITY_EDITOR
        private const string GOOGLE_PUBLIC_KEY =
            "MIIBIjANBgkqhkiG9w0BAQEFAAOCAQ8AMIIBCgKCAQEAgl9b1O3S9/28SfRBaSu6gtktZElUoOl1vv5Xy5Cy3IIpEiXL5BZRxBBDZVpUODmTS4s1ZzY33mMHeQYC9zuCH0wowMbBS1pp+ShUhmIWsImAL4cSLyzc3kzoRV4oD+NWe/46kFvrXJhd0UojmplOjJ5LT0fhhk05ucW/SJ2Q+tkR9MkU7ZZaJ4t9Z0zIF9ZKRpnOv/3fqmHSNO5LI1bRhNYPPuvk6qenBUS4lVdsafqX3V80u/8I/upaSknrPWGgW2U+mu1spHcjsa8HnwHOWvyVsHbH8q4pao8m3evCZz00zjcWyyZsGgaptJzyT0W+8kMN78ezCLxZ5t1f7PWOBQIDAQAB";
#endif

        public class Receipt
        {
            public string store;
            public string transactionID;
            public string payload;
        }

        public class PayloadAndroid
        {
            public string json;
            public string developerPayload;
            public string signature;
        }

        private const string VERSION = "1.0.2";
#if IAP_WRAPPER
        public static event Action<string> EventRestorePurchases;
#endif

        #region Public Variables

#if IAP_WRAPPER
        public static bool isInitialized => _storeController != null && _storeExtensionProvider != null;
#else
        public static bool isInitialized => false;
#endif

        #endregion Public Variables

        #region Private Variables

        private static IAPSettings _settings;

#if IAP_WRAPPER
        // Unity IAP
        private static IStoreController _storeController; // The Unity Purchasing system.

        private static IExtensionProvider _storeExtensionProvider; // The store-specific Purchasing subsystems.

        private static IIAPValidator _iapValidator;
#endif

#if IAP_WRAPPER
        private Action<string, PurchaseResultEnum> _eventPurchaseFailed;
        private Action<string> _eventPurchaseSuccess;

        private readonly Action<string, string, decimal, string, string, string, string> _eventPurchaseSuccessFull;
        private Product _productOnValidate;

        public IAPWrapper(Action<string, string, decimal, string, string, string, string> eventPurchaseSuccessFull)
        {
            _eventPurchaseSuccessFull = eventPurchaseSuccessFull;
        }
#endif

        #endregion Private Variables

        #region Getters / Setters

        public static IAPWrapper instance { get; private set; }

        public static string version => VERSION;

        /// <summary>
        ///     Референс на настройки IAP.
        /// </summary>
        public static IAPSettings settings
        {
            get
            {
                if (_settings == null)
                {
                    Setup();
                }

                ADebug.Assert(_settings == null, "Can't load IAPSettings!", "[IAPWrapper]");
                return _settings;
            }
        }

        #endregion Getters / Setters

        #region Unity Calls

        private void Awake()
        {
            instance = this;
        }

#if IAP_WRAPPER
        private void Start()
        {
            if (_storeController == null)
            {
                InitializePurchasing();
            }
        }

#endif

        #endregion Unity Calls

        #region Public Mehods
#if IAP_WRAPPER
        public static IAPProduct GetStoreProduct(string productId)
        {
            return settings.GetStoreProduct(productId);
        }

        public static IAPProduct GetStoreProductByName(string productName)
        {
            return settings.GetStoreProductByName(productName);
        }


        public static Product GetProductInfo(string productId)
        {
            return !isInitialized ? null : _storeController.products.WithID(productId);

            return null;
        }
#endif
#if IAP_WRAPPER
        public SubscriptionInfo GetSubscriptionInfo(string productName)
        {
            if (!isInitialized)
            {
                return default;
            }

            var product = _storeController.products.WithID(productName);
#if UNITY_ANDROID
            var metaData = product.metadata.GetGoogleProductMetadata();

            if (metaData == null || !product.availableToPurchase || string.IsNullOrEmpty(product.receipt) ||
                !ProductSupportSubscriptionManager(product.receipt))
            {
                return default;
            }

            var subscriptionManager = new SubscriptionManager(product, metaData.originalJson);

            return subscriptionManager.getSubscriptionInfo();

#elif UNITY_IOS
            var info = _storeExtensionProvider.GetExtension<IAppleExtensions>().GetIntroductoryPriceDictionary();

            if (product.availableToPurchase &&
              !string.IsNullOrEmpty(product.receipt) &&
               ProductSupportSubscriptionManager(product.receipt))
            {
                var json = (info == null || !info.ContainsKey(product.definition.storeSpecificId)) ? null : info[product.definition.storeSpecificId];
                var subscriptionManager = new SubscriptionManager(product, json);

                return subscriptionManager.getSubscriptionInfo();
            }
            return default;
#endif

            return default;
        }
#endif

        public static void BuyProduct(string productName, Action<string> successCallback, Action<string, PurchaseResultEnum> failCallback)
        {
#if IAP_WRAPPER
            instance._eventPurchaseSuccess = successCallback;
            instance._eventPurchaseFailed = failCallback;
            if (isInitialized)
            {
                var product = _storeController.products.WithID(productName);

                if (product != null && product.availableToPurchase)
                {
                    Debug.Log($"[IAPWrapper] >>>>>> purchasing product  [{productName}] productType = {product.definition.type}");

                    _storeController.InitiatePurchase(product);
                }
                else
                {
                    instance._eventPurchaseFailed?.Invoke(productName, PurchaseResultEnum.PurchaseFailed);
                    instance._eventPurchaseFailed = null;
                }
            }
            else
            {
                instance._eventPurchaseFailed?.Invoke(productName, PurchaseResultEnum.InitializationFailed);
                instance._eventPurchaseFailed = null;
            }
#endif
        }

        public static void RestorePurchases(Action<bool> callback)
        {
#if UNITY_IOS && IAP_WRAPPER
            Debug.Log("[IAPWrapper]: restore purchases started");
            var apple = _storeExtensionProvider.GetExtension<IAppleExtensions>();

            apple.RestoreTransactions((result) =>
            {
                Debug.LogFormat("[IAPWrapper]: restore purchases {0}", result ? "success" : "failed");

                callback?.Invoke(result);
            });
#endif
        }

        #endregion Public Mehods

        #region Private Methods

        private static void Setup()
        {
            _settings = null;
#if IAP_WRAPPER
            try
            {
                _settings = (IAPSettings)Resources.Load("TopCore/IAPSettings", typeof(IAPSettings));
#if UNITY_EDITOR
                if (_settings == null)
                {
                    //If the settings asset doesn't exist, then create it. We require a resources folder
                    if (!Directory.Exists(Application.dataPath + "/Resources"))
                    {
                        Directory.CreateDirectory(Application.dataPath + "/Resources");
                    }

                    if (!Directory.Exists(Application.dataPath + "/Resources/TopchanGames"))
                    {
                        Directory.CreateDirectory(Application.dataPath + "/Resources/TopchanGames");
                        ADebug.Warning("`Resources/TopchanGames` folder is required to store settings. It was created!", "[IAPWrapper]");
                    }

                    const string path = "Assets/Resources/TopchanGames/IAPSettings.asset";

                    if (File.Exists(path))
                    {
                        AssetDatabase.DeleteAsset(path);
                        AssetDatabase.Refresh();
                    }

                    var asset = ScriptableObject.CreateInstance<IAPSettings>();
                    AssetDatabase.CreateAsset(asset, path);
                    AssetDatabase.Refresh();

                    AssetDatabase.SaveAssets();
                    ADebug.Warning("Settings file didn't exist and was created.", "[IAPWrapper]");
                    Selection.activeObject = asset;

                    _settings = asset;
                }
#endif
            }
            catch (Exception aException)
            {
                ADebug.Error($"Error getting Settings: {aException}", "[IAPWrapper]");
            }
#endif
        }

#if IAP_WRAPPER
        private async void InitializePurchasing()
        {
            if (isInitialized)
            {
                return;
            }

            _iapValidator = new LocalValidator();
            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

#if UNITY_ANDROID
            string storeName = GooglePlay.Name;
#elif UNITY_IOS
        string storeName = AppleAppStore.Name;
#endif

            // Add managedProducts to the builder.
            foreach (var storeProduct in settings.storeProducts)
            {
                builder.AddProduct(
                    storeProduct.GetStoreProductID(),
                    storeProduct.GetProductType(),
                    new IDs
                    {
                        { storeProduct.GetStoreProductID(), storeName }
                    });
            }

            try
            {
                var options = new InitializationOptions()
                    .SetEnvironmentName("production");

                await UnityServices.InitializeAsync(options);
            }
            catch (Exception)
            {
                // An error occurred during initialization.
            }

            UnityPurchasing.Initialize(this, builder);
        }

#endif
#if IAP_WRAPPER
        private void ValidationResult(Product product, bool result)
        {
            if (result)
            {
                SendSuccessPurchaseEvent(product);
            }
            else
            {
                Debug.LogError("[IAPWrapper] >>>>>> validation failed");
                if (product != null && product.definition != null)
                {
                    instance._eventPurchaseFailed?.Invoke(product.definition.id, PurchaseResultEnum.ValidationFailed);
                }
            }

            if (_iapValidator != null && _iapValidator.isDeferredConfirmPurchase)
            {
                _storeController.ConfirmPendingPurchase(product);
            }
        }

        private void SendSuccessPurchaseEvent(Product product)
        {
            if (product?.receipt == null)
            {
                Debug.Log($"SendSuccessPurchaseEvent: product == null {product == null}");
                Debug.Log($"SendSuccessPurchaseEvent: product.receipt == null {product?.receipt == null}");
                return;
            }
            //Debug.Log($"SendSuccessPurchaseEvent: _settings == null {_settings == null}");
            //Debug.Log($"SendSuccessPurchaseEvent: product.metadata == null {product.metadata == null}");
            //Debug.Log($"SendSuccessPurchaseEvent: product.definition == null {product.definition == null}");

#if UNITY_ANDROID
#if UNITY_EDITOR
            string platformReceipt = string.Empty;
            string platformSignature = string.Empty;
#else
            var receipt = JsonUtility.FromJson<Receipt>(product.receipt);
            var receiptPayload = JsonUtility.FromJson<PayloadAndroid>(receipt.Payload);
            Debug.Log($"SendSuccessPurchaseEvent: receiptPayload == null {receiptPayload == null}");
            string platformReceipt = receiptPayload.json;
            string platformSignature = receiptPayload.signature;
#endif
#endif

#if UNITY_IOS
            var receipt = JsonUtility.FromJson<Receipt>(product.receipt);
            string platformReceipt = receipt.Payload;
            string platformSignature = receipt.TransactionID;
#endif
#if !UNITY_WEBGL
            Debug.LogFormat("[IAPWrapper] >>>>>> purchase success [{0}]", product.definition.id);
            instance._eventPurchaseSuccessFull?.Invoke(product.definition.id,
                                                       product.definition.storeSpecificId,
                                                       product.metadata.localizedPrice,
                                                       product.metadata.isoCurrencyCode,
                                                       platformReceipt,
                                                       platformSignature,
                                                       product.transactionID);

            instance._eventPurchaseSuccess?.Invoke(product.definition.id);
            instance._eventPurchaseSuccess = null;
            StatsWrapper.Track(TrackId.payment_succeed,
                               new[]
                               {
                                   ("inapp_id", product.definition.id),
                                   ("currency", product.metadata.isoCurrencyCode),
                                   ("price", product.metadata.localizedPrice.ToString(CultureInfo.InvariantCulture)),
                                   ("inapp_type", _settings.GetProductType(product.definition.id)),
                               });
#endif

#if APPMETRICA
            string currency = product.metadata.isoCurrencyCode;
            decimal price = product.metadata.localizedPrice;

            var revenue = new YandexAppMetricaRevenue(price, currency)
            {
                Receipt = new YandexAppMetricaReceipt {Data = platformReceipt, Signature = platformSignature}
            };
            AppMetrica.Instance.ReportRevenue(revenue);

#endif
        }

        private bool ProductSupportSubscriptionManager(string receipt)
        {
            var receiptWrapper = MiniJson.JsonDecode(receipt) as Dictionary<string, object>;

            if (receiptWrapper != null && (!receiptWrapper.ContainsKey("Store") || !receiptWrapper.ContainsKey("Payload")))
            {
                return false;
            }

            if (receiptWrapper == null)
            {
                return false;
            }

            string store = receiptWrapper["Store"] as string;

            if (!(receiptWrapper["Payload"] is string payload))
            {
                return false;
            }

            switch (store)
            {
                case GooglePlay.Name:
                {
                    var payloadWrapper = (Dictionary<string, object>)MiniJson.JsonDecode(payload);

                    if (!payloadWrapper.ContainsKey("json"))
                    {
                        return false;
                    }

                    var originalJsonPayloadWrapper = (Dictionary<string, object>)MiniJson.JsonDecode((string)payloadWrapper["json"]);
                    if (originalJsonPayloadWrapper == null || !originalJsonPayloadWrapper.ContainsKey("developerPayload"))
                    {
                        return false;
                    }

                    string developerPayloadJSON = originalJsonPayloadWrapper["developerPayload"] as string;

                    return MiniJson.JsonDecode(developerPayloadJSON) is Dictionary<string, object> developerPayloadWrapper &&
                           developerPayloadWrapper.ContainsKey("is_free_trial") &&
                           developerPayloadWrapper.ContainsKey("has_introductory_price_trial");
                }
                case AppleAppStore.Name:
                    return true;

                default:
                    return false;
            }
        }
#endif

        #endregion Private Methods

        #region AppsFlyerValidateReceipt

#if IAP_WRAPPER
#if USE_APPSFLYER_VALIDATOR

        public void didFinishValidateReceipt(string result)
        {
            ValidationResult(_productOnValidate, true);
            _productOnValidate = null;
        }

        public void didFinishValidateReceiptWithError(string error)
        {
            Debug.Log($"IAPWrapper: didFinishValidateReceiptWithError error = {error}");
            ValidationResult(_productOnValidate, false);
            _productOnValidate = null;
        }

#endif
#endif

        #endregion AppsFlyerValidateReceipt

        #region IStoteListener

#if IAP_WRAPPER
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            Debug.Log("[IAPWrapper] >>>>>> OnInitialized: PASS");

            _storeController = controller;
            _storeExtensionProvider = extensions;
        }

        public void OnInitializeFailed(InitializationFailureReason error)
        {
            Debug.LogError("[IAPWrapper] >>>>>> OnInitializeFailed InitializationFailureReason:" + error);
        }

        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            Debug.LogError("[IAPWrapper] >>>>>> OnInitializeFailed InitializationFailureReason:" + error);
        }

        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            if (instance._eventPurchaseSuccess == null) //Restore
            {
                if (args.purchasedProduct == null)
                {
                    Debug.Log("[IAPWrapper] >>>>>> Restore purchasedProduct is null");
                    return PurchaseProcessingResult.Complete;
                }

                Debug.Log($"[IAPWrapper] >>>>>> Restore product {args.purchasedProduct.definition.id}");
                EventRestorePurchases?.Invoke(args.purchasedProduct.definition.id);
                return PurchaseProcessingResult.Complete;
            }

#if USE_APPSFLYER_VALIDATOR
            _productOnValidate = args.purchasedProduct;
            string prodID = args.purchasedProduct.definition.id;
            string price = args.purchasedProduct.metadata.localizedPrice.ToString(CultureInfo.InvariantCulture);
            string currency = args.purchasedProduct.metadata.isoCurrencyCode;

            string receipt = args.purchasedProduct.receipt;
            var receiptToJSON = (Dictionary<string, object>)Json.Deserialize(_productOnValidate.receipt);
            var receiptPayload = (Dictionary<string, object>)Json.Deserialize((string)receiptToJSON["Payload"]);
#if UNITY_IOS
            var transactionID = args.purchasedProduct.transactionID;
#if DebugLog // MobileConsole Enabled
            AppsFlyer.setUseReceiptValidationSandbox(true);
#endif

            Debug.Log($"IAPWrapper: ProcessPurchase error = {prodID} price = {price} currency = {currency} transactionID = {transactionID}");
            AppsFlyer.validateAndSendInAppPurchase(prodID, price, currency, transactionID, null, this);
#elif UNITY_ANDROID
#if UNITY_EDITOR
            ValidationResult(_productOnValidate, true);
#else
                string purchaseData = (string)receiptPayload["json"];
                string signature = (string)receiptPayload["signature"];

                AppsFlyer.validateAndSendInAppPurchase(
                    GOOGLE_PUBLIC_KEY,
                    signature,
                    purchaseData,
                    price,
                    currency,
                    new Dictionary<string, string> {{"af_content_type", settings.GetProductType(prodID)}},
                    this);
#endif
#endif
            return PurchaseProcessingResult.Complete;

#else
            if (_iapValidator != null)
            {
                _iapValidator.Validate(args.purchasedProduct, ValidationResult);

                return _iapValidator.IsDeferredConfirmPurchase ? PurchaseProcessingResult.Pending : PurchaseProcessingResult.Complete;
            }
            SendSuccessPurchaseEvent(args.purchasedProduct);
            return PurchaseProcessingResult.Complete;
#endif
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            instance._eventPurchaseFailed?.Invoke(product.definition.id,
                                                  failureReason == PurchaseFailureReason.UserCancelled
                                                      ? PurchaseResultEnum.UserCancelled
                                                      : PurchaseResultEnum.PurchaseFailed);
        }

        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            instance._eventPurchaseFailed?.Invoke(product.definition.id,
                                                  failureDescription.reason == PurchaseFailureReason.UserCancelled
                                                      ? PurchaseResultEnum.UserCancelled
                                                      : PurchaseResultEnum.PurchaseFailed);
        }

#endif

        #endregion IStoteListener
    }
}