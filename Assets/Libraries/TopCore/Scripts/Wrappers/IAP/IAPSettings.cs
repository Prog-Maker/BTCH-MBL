using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace TopCore
{
    public class IAPSettings : ScriptableObject
    {
        public List<IAPProduct> storeProducts = new();

        public IAPProduct GetStoreProduct(string productId)
        {
            return storeProducts.FirstOrDefault(p => p.productId == productId || p.googlePlayId == productId || p.iOSId == productId);
        }

        public IAPProduct GetStoreProductByName(string productName)
        {
            return storeProducts.FirstOrDefault(p => p.productName == productName);
        }

        public string GetProductType(string productId)
        {
            var product = GetStoreProduct(productId);
            return product.productType.ToString();
        }
    }
}