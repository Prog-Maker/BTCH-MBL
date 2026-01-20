#if SIMPLE_PURCHASE_RUSTORE
    using RuStore.BillingClient;
    using static RuStore.BillingClient.Product;
#endif

namespace TopCore.IAP
{
    /// <summary>
    /// Convert Rustore data to SimpleIAP
    /// </summary>
    public class RustoreDataConverter
    {
#if SIMPLE_PURCHASE_RUSTORE
        public ProductInfo ConvertProduct(Product product)
        {
            var productInfo = new ProductInfo();
            
            productInfo.ProductID = product.productId;
            productInfo.ProductName = product.title;
            productInfo.IsAvailable = product.productStatus == ProductStatus.ACTIVE;
            productInfo.Kind = ConvertProductKind(product.productType);
            productInfo.PriceLable = product.priceLabel;
            productInfo.Price = ConvertPrice(product.price);
            productInfo.Currency = product.currency;

            return productInfo;
        }

        private ProductKind ConvertProductKind(ProductType productType)
        {
            return productType switch
            {
                ProductType.CONSUMABLE => ProductKind.Consumable,
                ProductType.NON_CONSUMABLE => ProductKind.NonConsumable,
                ProductType.SUBSCRIPTION => ProductKind.Subscription,
                _ => throw new System.NotImplementedException()
            };
        }

        private PurchaseState ConvertState(Purchase purchase)
        {
            switch(purchase.productType)
            {
                case ProductType.NON_CONSUMABLE:
                    return purchase.purchaseState == Purchase.PurchaseState.CONFIRMED ? PurchaseState.Paid : PurchaseState.Created;
                case ProductType.CONSUMABLE:
                    if (purchase.purchaseState == Purchase.PurchaseState.PAID)
                    {
                        return PurchaseState.Paid;
                    }
                    return PurchaseState.Created;

                case ProductType.SUBSCRIPTION:
                    if (purchase.purchaseState == Purchase.PurchaseState.CONFIRMED)
                    {
                        return PurchaseState.Paid;
                    }
                    else if (purchase.purchaseState == Purchase.PurchaseState.PAUSED)
                    {
                        return PurchaseState.Paused;
                    }

                    return PurchaseState.Created;
            }

            return PurchaseState.Created;;
        }

        private decimal ConvertPrice(int price)
        {
            var wholePart = price/100;
            var pointPart = price - wholePart * 100;

            return (decimal) (wholePart + pointPart/100f);
        }
#endif
    }
}