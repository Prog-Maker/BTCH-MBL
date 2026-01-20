using System;

namespace TopCore
{
    [Serializable]
    public class IAPProduct
    {
        #region Inner Classes

        //вводим дубликат енума от юнити, чтобы не сильно много вырезать в проектах без IAP
        public enum ProductType
        {
            Consumable = 0,
            NonConsumable = 1,
            Subscription = 2
        }

        #endregion Inner Classes

        public string productName;
        public bool active;

        public string productId;
        public ProductType productType;

        public bool overrideIds;
        public string googlePlayId;
        public string iOSId;

        internal string GetStoreProductID()
        {
#if UNITY_IOS
        return overrideIds ? iOSId : productId;
#elif UNITY_ANDROID
            return overrideIds ? googlePlayId : productId;
#else
        return productId;
#endif
        }

#if IAP_WRAPPER

        internal UnityEngine.Purchasing.ProductType GetProductType()
        {
            switch (productType)
            {
                case ProductType.Consumable:
                    return UnityEngine.Purchasing.ProductType.Consumable;

                case ProductType.NonConsumable:
                    return UnityEngine.Purchasing.ProductType.NonConsumable;

                case ProductType.Subscription:
                    return UnityEngine.Purchasing.ProductType.Subscription;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

#endif
    }
}