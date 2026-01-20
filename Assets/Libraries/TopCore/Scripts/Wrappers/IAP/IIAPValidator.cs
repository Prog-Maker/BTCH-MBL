#if IAP_WRAPPER
using System;
using UnityEngine.Purchasing;
#endif

namespace TopCore
{
    public interface IIAPValidator
    {
#if IAP_WRAPPER
        public bool isDeferredConfirmPurchase { get; }

        void Validate(Product product, Action<Product, bool> feedback);
#endif
    }
}