using UnityEngine;
using System;


#if SIMPLE_PURCHASE_RUSTORE
using RuStore.BillingClient;
#endif


namespace TopCore.IAP
{
    public class RustorePurchaseTask
    {
        private bool _isInvokeEvent;

#if SIMPLE_PURCHASE_RUSTORE
        private RuStoreBillingClient _billingClient;
#endif
        private ProductInfo _productInfo;

        private System.Action<ProductInfo> _onSuccess;
        private System.Action<RequestError> _onError;

        private Action _action;


#if SIMPLE_PURCHASE_RUSTORE
        public RustorePurchaseTask(RuStoreBillingClient billingClient, ProductInfo productInfo, string purchaseId, bool isInvokeEvent)
        {
            _billingClient = billingClient;
            _productInfo = productInfo;
            _isInvokeEvent = isInvokeEvent;

#if UNITY_EDITOR
            _action = () => SimplePurchase.OnPurchase(_productInfo);
#else
            _action = () =>
            {
                if (productInfo.Kind == ProductKind.Consumable)
                {
                    Debug.Log("[Consumable] is start Confirm!!!");

                    _billingClient.ConfirmPurchase(
                        purchaseId: purchaseId,
                        onFailure: (error) =>
                        {
                            Debug.Log($"Error confirm purchase!! Product ID {productInfo.ProductID}!! Error message {error.description}");
                            OnError(error.description);
                        },
                        onSuccess: () =>
                        {
                            OnSuccess();
                        }
                    );
                }
                else
                {
                    OnSuccess();
                }
            };
#endif
        }
#endif

        public void Invoke()
        {
            _action?.Invoke();
        }

        public void OnSuccess(System.Action<ProductInfo> callback)
        {
            _onSuccess = callback;
        }

        public void OnError(System.Action<RequestError> callback)
        {
            _onError = callback;
        }

        private void OnSuccess()
        {
            if (_isInvokeEvent)
            {
                SimplePurchase.OnPurchase(_productInfo);
            }

            _onSuccess?.Invoke(_productInfo);
            _onSuccess = null;
        }

        private void OnError(string message)
        {
            Debug.LogWarning($"Product confirm error! ID = {_productInfo.productId}");

            _onError?.Invoke(new RequestError(message));
            _onError = null;
        }
    }
}