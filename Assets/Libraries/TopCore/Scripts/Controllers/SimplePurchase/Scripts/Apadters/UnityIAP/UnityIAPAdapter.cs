using System;
using UnityEngine;
#if SIMPLE_PURCHASE_UNITY
using Unity.Services.Core;
using Unity.Services.Core.Environments;
using UnityEngine.Purchasing;
using UnityEngine.Purchasing.Extension;

#endif

namespace TopCore.IAP
{
    // SIMPLE_PURCHASE_UNITY
    public class UnityIAPAdapter : MonoBehaviour, IAdapter
#if SIMPLE_PURCHASE_UNITY
                                   , IDetailedStoreListener
#endif
    {
#if SIMPLE_PURCHASE_UNITY
        private IStoreController _storeController;
        private IExtensionProvider _storeExtensionProvider;
#endif
        private UnityIAPDataConverter _converter;
        private IIAPValidator _iapValidator;
        private bool _isInitialized;
        private Action _onSuccess;
        private Action<RequestError> _onError;
        private Action<ProductInfo> _onPurchaseSuccess;
        private Action<RequestError> _onPurchaseError;

        #region IAdapter

        public void Initialize(Action onSuccess, Action<RequestError> onError)
        {
#if SIMPLE_PURCHASE_UNITY
            _converter = new UnityIAPDataConverter();

            _onSuccess = onSuccess;
            _onError = onError;

            InitializePurchasing();
#else
            onError.Invoke(new RequestError("Unity In-app adater is disabled!"));
#endif
        }

        public void BuyProduct(string productID, Action<ProductInfo> onSuccess, Action<RequestError> onError)
        {
            if (!_isInitialized)
            {
                onError?.Invoke(new RequestError("UnityIAP Adapter is not initialized!"));
                return;
            }

#if SIMPLE_PURCHASE_UNITY
            var product = _storeController.products.WithID(productID);

            if (product != null && product.availableToPurchase)
            {
                _onPurchaseSuccess = onSuccess;
                _onPurchaseError = onError;
                _storeController.InitiatePurchase(product);
            }
            else
            {
                onError?.Invoke(new RequestError("Product is null or not available for purchase"));
            }
#else
            onError.Invoke(new RequestError("Unity In-app adater is disabled!"));
#endif
        }

        #endregion IAdapter

        public ProductInfo GetProduct(string productID)
        {
#if SIMPLE_PURCHASE_UNITY
            var product = _storeController.products.WithID(productID);

            return product == null ? null : _converter.ConvertProduct(product);
#else
            return null;
#endif
        }

        /// <summary>
        ///     Rustore Purchases. You should call this method manualy for IOS.
        /// </summary>
        /// <param name="OnSuccess"></param>
        /// <param name="OnError"></param>
        public void RestorePurchases(Action OnSuccess, Action<RequestError> OnError)
        {
#if SIMPLE_PURCHASE_UNITY && UNITY_IOS
            var apple = _storeExtensionProvider.GetExtension<IAppleExtensions>();

            apple.RestoreTransactions(result =>
            {
                if (result)
                {
                    OnSuccess?.Invoke();
                }
                else
                {
                    OnError?.Invoke(new RequestError("Restore purchases error!"));
                }
            });
#else
            OnSuccess?.Invoke();
#endif
        }

        public void CheckPaidProducts(Action onSuccess = null, Action<RequestError> onError = null) { }
        public bool IsSubscribedTo(string productID)
        {
#if SIMPLE_PURCHASE_UNITY
            var subscription = _storeController.products.WithID(productID);
            // If the product doesn't have a receipt, then it wasn't purchased and the user is therefore not subscribed.
            if (subscription == null)
            {
                Debug.LogWarning($"Subscription with id {productID} not found in products");
                return false;
            }

            if (subscription.receipt == null)
            {
                return false;
            }
            //The intro_json parameter is optional and is only used for the App Store to get introductory information.
            var subscriptionManager = new SubscriptionManager(subscription, null);

            // The SubscriptionInfo contains all of the information about the subscription.
            // Find out more: https://docs.unity3d.com/Packages/com.unity.purchasing@3.1/manual/UnityIAPSubscriptionProducts.html
            var info = subscriptionManager.getSubscriptionInfo();
            Debug.Log($"IsSubscribedTo: productID = {productID} info.isSubscribed() = {info.isSubscribed()}");
            return info.isSubscribed() == Result.True;
#else
            return false;
#endif
        }

        public SubscriptionInfo GetSubscriptionInfo(string productID)
        {
#if SIMPLE_PURCHASE_UNITY
            var subscription = _storeController.products.WithID(productID);
            // If the product doesn't have a receipt, then it wasn't purchased and the user is therefore not subscribed.
            if (subscription == null || subscription.receipt == null)
            {
                Debug.LogWarning($"Subscription with id {productID} not found in products");
                return null;
            }

            //The intro_json parameter is optional and is only used for the App Store to get introductory information.
            var subscriptionManager = new SubscriptionManager(subscription, null);

            // The SubscriptionInfo contains all of the information about the subscription.
            // Find out more: https://docs.unity3d.com/Packages/com.unity.purchasing@3.1/manual/UnityIAPSubscriptionProducts.html
            var info = subscriptionManager.getSubscriptionInfo();
            Debug.Log($"IsSubscribedTo: productID = {productID} info.isSubscribed() = {info.isSubscribed()}");
            var subscriptionInfo = new SubscriptionInfo
            {
                isActive = info.isSubscribed() == Result.True,
                isCancelled = info.isCancelled() == Result.True,
                cancelDate = info.getCancelDate(),
                expireDate = info.getExpireDate(),
            };

            return subscriptionInfo;
#else
            return null;
#endif
        }

        #region IDetailedStoreListener

#if SIMPLE_PURCHASE_UNITY

        // call automaticaly by Unity
        public void OnInitializeFailed(InitializationFailureReason error)
        {
            _onError?.Invoke(new RequestError("UnityIAP Adapter initialization error"));
        }

        // call automaticaly by Unity
        public void OnInitializeFailed(InitializationFailureReason error, string message)
        {
            _onError?.Invoke(new RequestError(message));
        }

        // call automaticaly by Unity
        public PurchaseProcessingResult ProcessPurchase(PurchaseEventArgs args)
        {
            //if (args.purchasedProduct != null)
            //{
            //    Debug.Log($"UnityIAPAdapter: ProcessPurchase product = {args.purchasedProduct.definition.id}");
            //}
            //else
            //{
            //    Debug.Log($"UnityIAPAdapter: ProcessPurchase product is null");
            //}
            if (_onPurchaseSuccess == null) //Restore
            {
                if (args.purchasedProduct == null)
                {
                    return PurchaseProcessingResult.Complete;
                }

                SimplePurchase.OnPurchase(_converter.ConvertProduct(args.purchasedProduct));
                return PurchaseProcessingResult.Complete;
            }

            if (_iapValidator != null)
            {
                _iapValidator.Validate(args.purchasedProduct, ValidationResult, args);

                return _iapValidator.IsDeferredConfirmPurchase ? PurchaseProcessingResult.Pending : PurchaseProcessingResult.Complete;
            }

            SendSuccessPurchaseEvent(args.purchasedProduct, args);
            return PurchaseProcessingResult.Complete;
        }

        // call automaticaly by Unity
        public void OnPurchaseFailed(Product product, PurchaseFailureReason failureReason)
        {
            _onPurchaseError?.Invoke(new RequestError($"Product purchase with id = {product.definition.id} is failed. Reason: ${failureReason}"));
            _onPurchaseError = null;
        }

        // call automaticaly by Unity
        public void OnPurchaseFailed(Product product, PurchaseFailureDescription failureDescription)
        {
            _onPurchaseError?.Invoke(new RequestError($"Product purchase with id = {product.definition.id} is failed. Reason: ${failureDescription.message}"));
            _onPurchaseError = null;
        }

        // call automaticaly by Unity
        public void OnInitialized(IStoreController controller, IExtensionProvider extensions)
        {
            _storeController = controller;
            _storeExtensionProvider = extensions;
            _isInitialized = true;
            _onSuccess?.Invoke();
        }

#endif

        #endregion IDetailedStoreListener

#if SIMPLE_PURCHASE_UNITY

        private async void InitializePurchasing()
        {
            if (_isInitialized)
            {
                return;
            }

            _iapValidator = new LocalValidator();

            var builder = ConfigurationBuilder.Instance(StandardPurchasingModule.Instance());

            var storeName = string.Empty;

#if UNITY_ANDROID
            storeName = GooglePlay.Name;
#elif UNITY_IOS
            storeName = AppleAppStore.Name;
#endif

            var productsIDs = SimplePurchase.GetProductIDs();

            // Add managedProducts to the builder.
            foreach (var productID in productsIDs)
            {
                var description = SimplePurchase.GetDescriptionByProductID(productID);

                builder.AddProduct(
                    description.GetProductID(AdapterKind.UnityIAP),
                    _converter.GetProductType(description.kind),
                    new IDs
                    {
                        { description.GetProductID(AdapterKind.UnityIAP), storeName }
                    });
            }

            try
            {
                var options = new InitializationOptions().SetEnvironmentName("production");
                await UnityServices.InitializeAsync(options);
            }
            catch (Exception)
            {
                // An error occurred during initialization.
            }

            Debug.Log("UnityPurchasing.Initialize");
            UnityPurchasing.Initialize(this, builder);
        }

#endif

#if SIMPLE_PURCHASE_UNITY

        private void ValidationResult(Product product, bool result, PurchaseEventArgs args)
        {
            if (result)
            {
                SendSuccessPurchaseEvent(product, args);
            }
            else
            {
                if (product != null && product.definition != null)
                {
                    _onPurchaseError?.Invoke(new RequestError($"Product purchase with id = {product.definition.id} is failed. Reason: validation failed"));
                    _onPurchaseError = null;
                }
            }

            if (_iapValidator != null && _iapValidator.IsDeferredConfirmPurchase)
            {
                _storeController.ConfirmPendingPurchase(product);
            }
        }

#endif

#if SIMPLE_PURCHASE_UNITY

        //        private void SendSuccessPurchaseEvent(Product product, PurchaseEventArgs args)
        //        {
        //            if (product?.receipt == null)
        //            {
        //                _onPurchaseError?.Invoke(new RequestError("Product receipt is null"));
        //                _onPurchaseError = null;
        //                return;
        //            }

        //            try
        //            {
        //                //  can be useful for future
        //                //var platformReceipt = string.Empty;
        //                //var platformSignature = string.Empty;

        //#if UNITY_ANDROID
        //#if !UNITY_EDITOR
        //            //var receipt = JsonUtility.FromJson<Receipt>(product.receipt);
        //            //var receiptPayload = JsonUtility.FromJson<PayloadAndroid>(receipt.payload);
        //            //platformReceipt = receiptPayload.json;
        //            //platformSignature = receiptPayload.signature;
        //#endif
        //#elif UNITY_IOS
        //            //var receipt = JsonUtility.FromJson<Receipt>(product.receipt);
        //            //platformReceipt = receipt.payload;
        //            //platformSignature = receipt.transactionID;
        //#endif
        //                _onPurchaseSuccess?.Invoke(_converter.ConvertProduct(product));
        //                _onPurchaseSuccess = null;
        //            }
        //            catch (Exception e)
        //            {
        //                _onPurchaseError?.Invoke(new RequestError("Product purchase failed."));
        //                _onPurchaseError = null;
        //            }
        //        }

        private void SendSuccessPurchaseEvent(Product product, PurchaseEventArgs args)
        {
            if (product?.receipt == null)
            {
                Debug.Log($"SendSuccessPurchaseEvent: product == null {product == null}");
                Debug.Log($"SendSuccessPurchaseEvent: product.receipt == null {product?.receipt == null}");
                return;
            }
#if UNITY_ANDROID
#if UNITY_EDITOR
            string platformReceipt = string.Empty;
            string platformSignature = string.Empty;
#else
            //var receipt = JsonUtility.FromJson<Receipt>(product.receipt);
            //var receiptPayload = JsonUtility.FromJson<PayloadAndroid>(receipt.payload);
            //Debug.Log($"SendSuccessPurchaseEvent: receiptPayload == null {receiptPayload == null}");
            //string platformReceipt = receiptPayload.json;
            //string platformSignature = receiptPayload.signature;
#endif
#endif

#if UNITY_IOS
            //var receipt = JsonUtility.FromJson<Receipt>(product.receipt);
            //string platformReceipt = receipt.payload;
            //string platformSignature = receipt.transactionID;
#endif
#if !UNITY_WEBGL
            Debug.LogFormat("[IAPWrapper] >>>>>> purchase success [{0}]", product.definition.id);
            //instance._eventPurchaseSuccessFull?.Invoke(product.definition.id,
            //                                           product.definition.storeSpecificId,
            //                                           product.metadata.localizedPrice,
            //                                           product.metadata.isoCurrencyCode,
            //                                           platformReceipt,
            //                                           platformSignature,
            //                                           product.transactionID);

            //instance._eventPurchaseSuccess?.Invoke(product.definition.id);
            //instance._eventPurchaseSuccess = null;

            _onPurchaseSuccess?.Invoke(_converter.ConvertProduct(product));
            _onPurchaseSuccess = null;
            string itemType = GetProduct(product.definition.id).kind.ToString();
            int price = Convert.ToInt32(product.metadata.localizedPrice * 100);
            //Debug.Log($"StatsWrapper.OnIAPPurchase: isoCurrencyCode = {product.metadata.isoCurrencyCode} price = {price} itemType = {itemType} id = {product.definition.id}");
            StatsWrapper.OnIAPPurchase(product.metadata.isoCurrencyCode, price, itemType, product.definition.id, "shop");

#endif

#if APPMETRICA
            //TODO если нужна отправка revenue переделать под новую версию AppMetrica
            //string currency = product.metadata.isoCurrencyCode;
            //decimal statPrice = product.metadata.localizedPrice;

            //var revenue = new YandexAppMetricaRevenue(statPrice, currency)
            //{
            //    Receipt = new YandexAppMetricaReceipt {Data = platformReceipt, Signature = platformSignature}
            //};
            //AppMetrica.ReportRevenue(revenue);

#endif
        }

#endif
    }
}