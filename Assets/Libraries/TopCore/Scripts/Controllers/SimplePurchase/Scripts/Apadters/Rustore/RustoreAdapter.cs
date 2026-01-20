using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


#if SIMPLE_PURCHASE_RUSTORE
using RuStore.BillingClient;
#endif

namespace TopCore.IAP
{
    /// <summary>
    /// Rustore Adapter for SimplePurchase
    /// </summary>
    public class RustoreAdapter : MonoBehaviour, IAdapter
    {
        private RustoreDataConverter _converter;

#if SIMPLE_PURCHASE_RUSTORE
        private RuStoreBillingClient _billingClient;
        private Dictionary<string, Product> _products;
        private bool _isInitialized;
#endif
        private bool _isReady;

        // Rustore Initialize realisation
        public void Initialize(Action onSuccess, Action<RequestError> onError)
        {
            //Debug.Log("RustoreAdapter: Initialization stated; ");

            if (_isReady)
            {
                onSuccess?.Invoke();
                return;
            }

#if SIMPLE_PURCHASE_RUSTORE
            if (_isInitialized)
            {
                return;
            }

#if UNITY_EDITOR
            DebugInit(onSuccess);
            _isInitialized = true;
#else
            if (!_isInitialized)
            {
                _isInitialized = true;
                _converter = new RustoreDataConverter();
                _billingClient = RuStoreBillingClient.Instance;
                _products = new Dictionary<string, Product>();
                _billingClient.Init();
                StartCoroutine(CheckPurchasesAvailability(onSuccess, onError));
            }
#endif
#else
            onError?.Invoke(new RequestError("Rustore adapter is not enabled"));
#endif
        }

        // Rustore BuyProduct realisation
        public void BuyProduct(string productID, Action<ProductInfo> onSuccess, Action<RequestError> onError)
        {
            if (!_isReady)
            {
                onError?.Invoke(new RequestError("Bulling is not initialized or not available"));
                return;
            }

#if SIMPLE_PURCHASE_RUSTORE
#if UNITY_EDITOR
            SimulatePuchaseProuduct(productID, onSuccess, onError);
#else
            PurchaseProduct(productID, onSuccess, onError);
#endif
#endif
        }

        // Rustore GetProduct realisation
        public ProductInfo GetProduct(string productID)
        {
            if (!_isReady)
            {
                return null;
            }
#if SIMPLE_PURCHASE_RUSTORE
#if UNITY_EDITOR
            return CreateDubugProductInfo(productID);
#else
            if (!_products.ContainsKey(productID))
            {
                return null;
            }

            return _converter.ConvertProduct(_products[productID]);
#endif
#else
            return null;
#endif
        }

        // Rustore RestorePurchases realisation
        public void RestorePurchases(Action onSuccess, Action<RequestError> onError)
        {
            onError?.Invoke(new RequestError("Unsupported operation"));
        }

        // Rustore check PAID purchases
        public void CheckPaidProducts(Action onSuccess = null, Action<RequestError> onError = null)
        {
#if SIMPLE_PURCHASE_RUSTORE
#if UNITY_ANDROID || UNITY_IOS

            if (_billingClient == null)
            {
                return;
            }

            _billingClient.GetPurchases(
                onFailure: (error) =>
                {
                    onError?.Invoke(new RequestError("Purchase is succesed but there is validation error" + error.description));
                },
                onSuccess: (result) =>
                {
                    foreach (var purchase in result)
                    {
                        var product = GetProduct(purchase.productId);

                        if (product == null)
                        {
                            continue;
                        }

                        if (purchase.productType == Product.ProductType.CONSUMABLE && purchase.purchaseState == Purchase.PurchaseState.PAID)
                        {
                            // create Task
                            var task = new RustorePurchaseTask(_billingClient, product, purchase.purchaseId, true);
                            task.Invoke();
                        }

                        if ((purchase.productType == Product.ProductType.NON_CONSUMABLE || purchase.productType == Product.ProductType.SUBSCRIPTION)
                            && (purchase.purchaseState == Purchase.PurchaseState.CONFIRMED || purchase.purchaseState == Purchase.PurchaseState.PAID))
                        {
                            SimplePurchase.OnPurchase(product);
                        }
                    }

                    onSuccess?.Invoke();
                }
            );
#endif
#endif
        }

        public bool IsSubscribedTo(string productID)
        {
            return false;
        }

        public SubscriptionInfo GetSubscriptionInfo(string productID)
        {
            return null;
        }

        private IEnumerator CheckPurchasesAvailability(Action onSuccess, Action<RequestError> onError)
        {
            yield return new WaitForEndOfFrame();

            //Debug.Log("RuStore Billing SDK is IsInitialized - " + _billingClient.IsInitialized);

#if SIMPLE_PURCHASE_RUSTORE
            _billingClient.CheckPurchasesAvailability(
                onFailure: (error) =>
                {
                    _isInitialized = false;
                    onError(new RequestError(error.description));
                },
                onSuccess: (result) =>
                {
                    if (result.isAvailable)
                    {
                        LoadProducts(onSuccess, onError);
                    }
                    else
                    {
                        _isInitialized = false;
                        onError?.Invoke(new RequestError("Billing is not available!"));
                    }
                }
            );
#else
            onError?.Invoke(new RequestError("Restore adapter not enabled"));
#endif
        }

        private void LoadProducts(Action onSuccess, Action<RequestError> onError)
        {
            var products = new List<string>();
            var productIDs = SimplePurchase.GetProductIDs();

#if SIMPLE_PURCHASE_RUSTORE
            _billingClient.GetProducts
            (
                productIds: productIDs,

                onFailure: (error) =>
                {
                    onError?.Invoke(new RequestError(error.description));
                },
                onSuccess: (productList) =>
                {
                    _isReady = true;

                    _products.Clear();
                    productList.ForEach(product => _products.Add(product.productId, product));

                    CheckPurchasesOnInit(onSuccess, onError);
                }
            );
#else
            onError?.Invoke(new RequestError("Restore adapter not enabled"));
#endif
        }

        private void PurchaseProduct(string productID, Action<ProductInfo> onSuccess, Action<RequestError> onError)
        {
#if SIMPLE_PURCHASE_RUSTORE
            _billingClient.PurchaseProduct(
                productId: productID,
                quantity: 1,
                developerPayload: null,
                onFailure: (error) =>
                {
                    onError?.Invoke(new RequestError(error.description));
                },
                onSuccess: (result) =>
                {
                    var paymentResult = result as PaymentSuccess;

                    if (paymentResult != null)
                    {
                        ProductInfo product = GetProduct(paymentResult.productId);

                        if (product == null)
                        {
                            onError?.Invoke(new RequestError($"Purchase success, but there is no product with id = {product.ProductID}"));
                        }
                        else
                        {
                            var task = new RustorePurchaseTask(_billingClient, product, paymentResult.purchaseId, false);
                            task.OnSuccess(onSuccess);
                            task.OnError(onError);
                            task.Invoke();
                        }
                    }
                    else
                    {
                        onError?.Invoke(new RequestError("Payment result is failed"));
                    }
                }
            );
#endif
        }

#if SIMPLE_PURCHASE_RUSTORE
        private int FindPurchase(string productID, List<Purchase> purchases)
        {
            return purchases.FindIndex(p => p.productId == productID);
        }
#endif
        private void CheckPurchasesOnInit(Action onSuccess, Action<RequestError> onError)
        {
#if SIMPLE_PURCHASE_RUSTORE

#if UNITY_ANDROID || UNITY_IOS

            CheckPaidProducts(onSuccess, onError);
            //_billingClient.GetPurchases(
            //    onFailure: (error) =>
            //    {
            //        onError?.Invoke(new RequestError("Purchase is succesed but there is validation error" + error.description));
            //    },
            //    onSuccess: (result) =>
            //    {
            //        foreach (var purchase in result)
            //        {
            //            var product = GetProduct(purchase.productId);

            //            if (product == null)
            //            {
            //                continue;
            //            }

            //            if (purchase.productType == Product.ProductType.CONSUMABLE && purchase.purchaseState == Purchase.PurchaseState.PAID)
            //            {
            //                // create Task
            //                var task = new RustorePurchaseTask(_billingClient, product, purchase.purchaseId, true);
            //                task.Invoke();
            //            }

            //            if ((purchase.productType == Product.ProductType.NON_CONSUMABLE || purchase.productType == Product.ProductType.SUBSCRIPTION)
            //                && (purchase.purchaseState == Purchase.PurchaseState.CONFIRMED || purchase.purchaseState == Purchase.PurchaseState.PAID))
            //            {
            //                SimplePurchase.OnPurchase(product);
            //            }
            //        }

            //        onSuccess?.Invoke();
            //    }
            //);

#elif UNITY_EDITOR && (!UNITY_ANDROID || !UNITY_IOS)
            onSuccess?.Invoke();
#endif
#else
            onError?.Invoke(new RequestError("Rustore adapter is not enabled"));
#endif
        }

        #region Debug in-editor 
#if SIMPLE_PURCHASE_RUSTORE && UNITY_EDITOR
        private void DebugInit(Action callback)
        {

            _isReady = true;
            _products = new Dictionary<string, Product>();
            callback?.Invoke();
            return;
        }

        private void SimulatePuchaseProuduct(string productID, System.Action<ProductInfo> onSuccess, System.Action<RequestError> onError)
        {
            var description = SimplePurchase.GetDescriptionByProductID(productID);

            if (description == null)
            {
                onError?.Invoke(new RequestError($"No description with productID = {productID}"));
            }
            else
            {
                var isEmpty = string.IsNullOrEmpty( description.GetProductID(AdapterKind.Rustore));

                if (isEmpty)
                {
                    onError?.Invoke(new RequestError("Product is empty!"));
                }
                else
                {
                    onSuccess?.Invoke(new ProductInfo
                    {
                        ProductID = productID,
                        Kind = description.Kind,
                        PriceLable = "10.00",
                        Price = 10.00M,
                        IsAvailable = true,
                        Currency = "₽"

                    });
                }
            }
        }

        private ProductInfo CreateDubugProductInfo(string productID)
        {
            var description = SimplePurchase.GetDescriptionByProductID(productID);

            if (description == null)
            {
                Debug.Log($"ID ={productID} NOT FOUND");
                return null;
            }
            else
            {
                var isEmpty = string.IsNullOrEmpty(description.GetProductID(AdapterKind.Rustore));
                return new ProductInfo
                {
                    ProductID = productID,
                    ProductName = description.ProuductName,
                    Kind = description.Kind,
                    IsAvailable = true,
                    PriceLable = isEmpty ? string.Empty : "₽10.00",
                    Price = isEmpty ? 0M : 10.00M,
                    Currency = isEmpty ? string.Empty : "₽"
                };
            }
        }
#endif

        #endregion

    }
}
