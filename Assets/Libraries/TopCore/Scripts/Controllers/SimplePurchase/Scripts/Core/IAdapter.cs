using System;

namespace TopCore.IAP
{
    public interface IAdapter
    {
        void Initialize(Action onSuccess, Action<RequestError> onError);

        ProductInfo GetProduct(string productID);

        void RestorePurchases(Action onSuccess, Action<RequestError> onError);

        void BuyProduct(string productID, Action<ProductInfo> onSuccess, Action<RequestError> onError);

        void CheckPaidProducts(Action onSuccess = null, Action<RequestError> onError = null);
        bool IsSubscribedTo(string productID);
        SubscriptionInfo GetSubscriptionInfo(string productID);
    }
}