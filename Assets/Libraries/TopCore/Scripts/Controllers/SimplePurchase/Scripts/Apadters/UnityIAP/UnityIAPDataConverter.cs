using System;
#if SIMPLE_PURCHASE_UNITY
using UnityEngine;
using UnityEngine.Purchasing;
#endif

namespace TopCore.IAP
{
    // SIMPLE_PURCHASE_UNITY
    public class UnityIAPDataConverter
    {
#if SIMPLE_PURCHASE_UNITY

        public ProductType GetProductType(ProductKind kind)
        {
            switch (kind)
            {
                case ProductKind.Consumable:
                    return ProductType.Consumable;

                case ProductKind.NonConsumable:
                    return ProductType.NonConsumable;

                case ProductKind.Subscription:
                    return ProductType.Subscription;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private ProductKind GetProductKind(ProductType productType)
        {
            switch (productType)
            {
                case ProductType.Consumable:
                    return ProductKind.Consumable;

                case ProductType.NonConsumable:
                    return ProductKind.NonConsumable;

                case ProductType.Subscription:
                    return ProductKind.Subscription;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public ProductInfo ConvertProduct(Product product)
        {
            //Debug.Log($"ConvertProduct: product.metadata.localizedPriceString = {product.metadata.localizedPriceString} isoCurrencyCode = {product.metadata.isoCurrencyCode}");
            var result = new ProductInfo
            {
                productId = product.definition.storeSpecificId,
                productName = string.Empty,
                kind = GetProductKind(product.definition.type),
                isAvailable = product.availableToPurchase,
                priceLable = product.metadata.localizedPriceString,
                price = product.metadata.localizedPrice,
                currency = product.metadata.isoCurrencyCode
            };

            return result;
        }

#endif
    }
}