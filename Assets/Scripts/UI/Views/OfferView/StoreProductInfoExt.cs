using System;
using I2.Loc;
using StandaloneHumster;
using TopCore.Store;

namespace TopCore.UI
{
    public static class StoreProductInfoExt
    {
        public static StoreProductInfo ToStoreProductInfo(this StoreProductData productData)
        {
            var productInfo = new StoreProductInfo
            {
                storeProductId = productData.storeProductId,
                background = productData.background,
                icon = productData.icon,
                showViewOnClick = productData.showViewOnClick
            };

            #region Properties Inner Methods

            string GetRewardText()
            {
                if (productData.content.items.Length == 0)
                {
                    return string.Empty;
                }

                var firstContentItem = productData.content.items[0];
                return firstContentItem.GetTitle();
            }

            string GetPriceText()
            {
                if (productData.purchaseSource == PurchaseSourceEnum.InAppStore)
                {
                    if (GameIapManager.IsSubscriptionProduct(productData.inAppProduct.productId))
                    {
                       return $"{GameIapManager.GetLocalizedProductPrice(productData.inAppProduct.productId)} / {ScriptLocalization.Labels.PerWeek}";
                    }
                    return GameIapManager.GetLocalizedProductPrice(productData.inAppProduct.productId); //"$6.66";//VoodooSauce.GetLocalizedProductPrice(productData.inAppProduct.productId) ?? string.Empty;
                }

                int iconIndex = GameWallet.GetCurrencyIconIndex(productData.gameProduct.currency);
                var price = productData.gameProduct.GetPrice();
                return GameWallet.HasCurrency(productData.gameProduct.currency, price) ? 
                           $"<sprite={iconIndex}>{price.ToRoundedString()}" : 
                           $"<sprite={iconIndex}><color=red>{price.ToRoundedString()}</color>";
            }

            string GetDiscountPriceText()
            {
                if (productData == null)
                {
                    throw new NullReferenceException("StoreProductInfoExt: productData is null");
                }

                return null;
                //Debug.Log($"GetDiscountPriceText: storeProductId = {productData.storeProductId}");

                //var product = VoodooSauce.GetProduct(productData.inAppProduct.productId);
                //if (product == null)
                //{
                //    Debug.LogWarning($"IAP Product with id {productData.inAppProduct.productId} not found in VoodooSettings.");
                //    return string.Empty;
                //    //throw new NullReferenceException($"IAP Product with id {productData.inAppProduct.productId} not found in VoodooSettings.");
                //}

                //double fullPrice = product.LocalizedPriceInfo.price;
                //var discountProperty = productData.productProperties.FirstOrDefault(e => e.propertyName == StoreProductPropertyNameEnum.DiscountPrice);
                //if (discountProperty == null)
                //{
                //    return null;
                //}
                //float discountValue = discountProperty.discountValue;
                //double discountPrice = Math.Round(fullPrice * 100f / (100f - discountValue), 0);
                //string price = GetPriceText();
                //if (price == null)
                //{
                //    throw new NullReferenceException($"Price is null for {productData.inAppProduct.productId}.");
                //}
                //bool isCurrencySymbolFirst = price.IndexOfAny("0123456789".ToCharArray()) > 0;
                //var nfi = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
                //nfi.NumberGroupSeparator = " ";
                //string discountPriceText = isCurrencySymbolFirst
                //                               ? $"{price.GetCurrencySymbol()}{discountPrice.ToString("n", nfi)}"
                //                               : $"{discountPrice.ToString("n", nfi)}{price.GetCurrencySymbol()}";
                //return discountPriceText;
            }

            #endregion Properties Inner Methods

            foreach (var property in productData.productProperties)
            {
                switch (property.propertyName)
                {
                    case StoreProductPropertyNameEnum.None:
                        break;

                    case StoreProductPropertyNameEnum.Label:
                        string labelText = property.needLocalizeLabelText ? LocWrapper.GetTranslation(property.labelText) : property.labelText;
                        productInfo.properties.Add(PropertyNameEnum.Label, labelText);
                        break;

                    case StoreProductPropertyNameEnum.Reward:
                        productInfo.properties.Add(PropertyNameEnum.Reward, GetRewardText());
                        break;

                    case StoreProductPropertyNameEnum.Timer:
                        productInfo.properties.Add(PropertyNameEnum.Timer, property.duration.ToString());
                        break;

                    case StoreProductPropertyNameEnum.FakeTimer:
                        productInfo.properties.Add(PropertyNameEnum.FakeTimer, property.duration.ToString());
                        break;

                    case StoreProductPropertyNameEnum.DiscountPercent:
                        productInfo.properties.Add(PropertyNameEnum.DiscountPercent, $"-{property.discountValue}%");
                        break;

                    case StoreProductPropertyNameEnum.RemoveAds:
                        productInfo.properties.Add(PropertyNameEnum.RemoveAds, null);
                        break;

                    case StoreProductPropertyNameEnum.Price:
                        productInfo.properties.Add(PropertyNameEnum.Price, GetPriceText());
                        break;

                    case StoreProductPropertyNameEnum.Title:
                        productInfo.properties.Add(PropertyNameEnum.Title, productData.title);
                        break;

                    case StoreProductPropertyNameEnum.DiscountPrice:
                        productInfo.properties.Add(PropertyNameEnum.DiscountPrice, GetDiscountPriceText());
                        break;

                    case StoreProductPropertyNameEnum.ClaimCount:
                        productInfo.properties.Add(PropertyNameEnum.ClaimCount, $"x{productData.claimCountLeft}");
                        break;

                    case StoreProductPropertyNameEnum.ButtonAd:
                        productInfo.properties.Add(PropertyNameEnum.ButtonAd, null);
                        break;
                    
                    case StoreProductPropertyNameEnum.ButtonClaim:
                        productInfo.properties.Add(PropertyNameEnum.ButtonClaim, null);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException();
                }
            }

            foreach (var contentItem in productData.content.items)
            {
                string title = contentItem.GetTitle();
                var icon = contentItem.GetIcon();
                productInfo.content.Add(new StoreProductInfo.ProductContentItem(contentItem.contentType, title, icon));
            }

            return productInfo;
        }
    }
}