using System;
using System.Collections.Generic;
using UnityEngine;

namespace TopCore.IAP
{
    // SIMPLE_PURCHASE_XSOLLA
    public class XSollaAdapter : MonoBehaviour, IAdapter
    {
        private XSollaDataConverter _converter;

        public void Initialize(Action OnSuccess, Action<RequestError> OnError)
        {
            _converter = new XSollaDataConverter();

            throw new NotImplementedException();
        }

        public void BuyProduct(string productID, Action<ProductInfo> OnSuccess, Action<RequestError> OnError)
        {
            throw new NotImplementedException();
        }

        public ProductInfo GetProduct(string productID)
        {
            throw new NotImplementedException();
        }

        public void RestorePurchases(Action OnSuccess, Action<RequestError> OnError)
        {
            throw new NotImplementedException();
        }

        public void CheckPaidProducts(Action onSuccess = null, Action<RequestError> onError = null)
        {
            throw new NotImplementedException();
        }

        public bool IsSubscribedTo(string productID)
        {
            return false;
        }

        public SubscriptionInfo GetSubscriptionInfo(string productID)
        {
            return null;
        }
    }
}