using System;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore.IAP
{
    public class SimplePurchase : MonoBehaviour
    {
        public static readonly string Version = "0.1.0";
        private const string INIT_ERROR_MESSAGE = "Initialization error!";
        private static SimplePurchase _instance;

        public static event Action EventReady;
        public static event Action<ProductInfo> EventPurchase;
        public static event Action<RequestError> EventInitFailed;

        [Expandable] public ProductDescriptionList products;

        public AdapterKind adapterKind { get; set; }
        public static bool isReady { get; private set; }
        public IAdapter adapter { get; private set; }

        public static AdapterKind currentAdater => _instance.adapterKind;

        private void Awake()
        {
            if (_instance == null)
            {
                _instance = this;
            }
        }

        public static void Initialize()
        {
#if UNITY_WEBGL
            return;
#endif
            if (isReady)
            {
                return;
            }

            if (_instance.adapter == null)
            {
#if SIMPLE_PURCHASE_RUSTORE
            _instance.adapterKind = AdapterKind.Rustore;
            _instance.adapter = _instance.gameObject.AddComponent<RustoreAdapter>();
#elif SIMPLE_PURCHASE_UNITY
                _instance.adapterKind = AdapterKind.UnityIAP;
                _instance.adapter = _instance.gameObject.AddComponent<UnityIAPAdapter>();
#elif SIMPLE_PURCHASE_XSOLLA
            _instance.adapterKind = AdapterKind.XSolla;
            _instance.adapter = _instance.gameObject.AddComponent<XSollaAdapter>();
#endif
            }

            if (_instance.adapter == null)
            {
                OnInitializeFail(new RequestError("There is no available adapter! Please, enable any adapter!"));
                return;
            }

            _instance.adapter.Initialize(OnInitializeSuccess, OnInitializeFail);
        }

        /// <summary>
        ///     Get purchase adapter
        /// </summary>
        /// <returns></returns>
        public static IAdapter GetAdapter()
        {
            return _instance.adapter;
        }

        public static void CheckPaidProducts()
        {
            _instance.adapter.CheckPaidProducts();
        }

        /// <summary>
        ///     Get product description by productID
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public static ProductDescription GetDescriptionByProductID(string productID)
        {
            return _instance.products.GetProductDescriptionByID(_instance.adapterKind, productID);
        }

        /// <summary>
        ///     Get product name by productID
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public static string GetProductNameByProductID(string productID)
        {
            return _instance.products.GetProductDescriptionByID(_instance.adapterKind, productID)?.prouductName;
        }

        /// <summary>
        ///     Get Product Kind by productID
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public static ProductKind GetProductKind(string productID)
        {
            return ProductKind.NonConsumable;
        }

        /// <summary>
        ///     Get product description by productName
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        public static ProductDescription GetDescriptionByProductName(string productName)
        {
            return _instance.products.GetProductDescriptionByName(productName);
        }

        /// <summary>
        ///     Get all productIDs
        /// </summary>
        /// <returns></returns>
        public static string[] GetProductIDs()
        {
            return _instance.products.GetProductsIDs(_instance.adapterKind);
        }

        /// <summary>
        ///     Get Production iformation by product id.
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="OnSuccess"></param>
        /// <param name="OnError"></param>
        public static ProductInfo GetProduct(string productName)
        {
            if (!isReady)
            {
                return null;
            }

            string productID = GetProductIdByName(productName);
            return _instance.adapter.GetProduct(productID);
        }

        /// <summary>
        ///     Restore purchases, especialy needed by iOS.
        /// </summary>
        /// <param name="onSuccess"></param>
        /// <param name="onError"></param>
        public static void RestorePurchases(Action onSuccess, Action<RequestError> onError)
        {
            if (!isReady)
            {
                onError(new RequestError(INIT_ERROR_MESSAGE));
                return;
            }

            _instance.adapter.RestorePurchases(onSuccess, onError);
        }

        /// <summary>
        ///     Buy product by product id. Don't foget to call ConfirmPurchase on Success.
        /// </summary>
        /// <param name="productID"></param>
        /// <param name="onSuccess"></param>
        /// <param name="onError"></param>
        public static void BuyProduct(string productName, Action<ProductInfo> onSuccess, Action<RequestError> onError)
        {
            if (!isReady)
            {
                onError(new RequestError(INIT_ERROR_MESSAGE));
                return;
            }

            string productID = GetProductIdByName(productName);
            _instance.adapter.BuyProduct(productID, onSuccess, onError);
        }

        public static bool IsSubscribedTo(string productName)
        {
            if (!isReady)
            {
                Debug.LogWarning("simple purchases is not ready.");
                return false;
            }

            string productID = GetProductIdByName(productName);
            return _instance.adapter.IsSubscribedTo(productID);
        }

        public static void OnPurchase(ProductInfo productInfo)
        {
            EventPurchase?.Invoke(productInfo);
        }

        public static void SetOnRestore() { }

        private static void OnInitializeSuccess()
        {
            Debug.Log("SimplePurchase: OnInitializeSuccess");
            isReady = true;
            EventReady?.Invoke();
        }

        public static SubscriptionInfo GetSubscriptionInfo(string productName)
        {
            if (!isReady)
            {
                Debug.LogWarning("simple purchases is not ready.");
                return null;
            }

            string productID = GetProductIdByName(productName);
            return _instance.adapter.GetSubscriptionInfo(productID);
        }
        #region Private Methods

        private static void OnInitializeFail(RequestError error)
        {
            Debug.LogError($"SimplePurchase: OnInitializeFail error = {error.message} {error}");
            EventInitFailed?.Invoke(error);
        }

        /// <summary>
        ///     Get product Id  by productName
        /// </summary>
        /// <param name="productID"></param>
        /// <returns></returns>
        private static string GetProductIdByName(string productName)
        {
            var product = GetDescriptionByProductName(productName);
            if (product == null)
            {
                throw new NullReferenceException($"Product with name {productName} not found in products");
            }

            string productID = product.GetProductID(currentAdater);
            return productID;
        }

        #endregion Private Methods


    }
}