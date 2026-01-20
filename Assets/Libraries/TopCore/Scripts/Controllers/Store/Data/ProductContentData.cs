using System;
using NaughtyAttributes;
using StandaloneHumster;
using TopCore;
using UnityEngine;
using UnityEngine.Serialization;

namespace TopCore.Store
{
    /// <summary>
    ///     Список содержимого покупки
    /// </summary>
    [CreateAssetMenu(menuName = "Data/Game/Store/StoreContentData")]
    public class ProductContentData : SaveableScriptable
    {
        public ProductContentOpenTypeEnum openType;
        public ProductContentItem[] items;
    }

    public enum ProductContentOpenTypeEnum
    {
        None = 0,
        PopUp = 1,
        LootBoxView = 2,
    }

    public enum ProductContentTypeEnum
    {
        None = 0,
        RemoveAd = 1,
        Chest = 2,
        Currency = 3
    }

    [Serializable]
    public class ProductContentItem
    {
        public const string REMOVE_AD_TERM = "Dialogs/RemoveAdTitle";

        public ProductContentTypeEnum contentType;
        [ShowIf(nameof(isCurrency))] [AllowNesting] public CurrencyNameEnum currencyName;
        [ShowIf(nameof(isCurrency))] [AllowNesting] public Sprite icon;
        [ShowIf(nameof(isCurrency))] [AllowNesting] public int amount;
        [ShowIf(nameof(isCurrency))] [AllowNesting] public bool calculatedAmount;
        [ShowIf(nameof(calculatedAmount))] [AllowNesting] public StoreProductAmountCalc amountCalc;
        [ShowIf(nameof(calculatedAmount))] [AllowNesting] public string amountPrefix;
        [ShowIf(nameof(isCurrency))] [AllowNesting] public bool showCurrencySymbol;
        [ShowIf(nameof(isCurrency))] [AllowNesting] public int flyingItemsCount;
        [ShowIf(nameof(contentType), ProductContentTypeEnum.Chest)] [AllowNesting] public ChestData chestData;

        private bool isCurrency => contentType is ProductContentTypeEnum.Currency;

        public EBigInteger GetAmount()
        {
            return calculatedAmount ? amountCalc.GetCount() : amount;
        }

        public string GetTitle()
        {
            switch (contentType)
            {
                case ProductContentTypeEnum.None:
                    break;

                case ProductContentTypeEnum.RemoveAd:
                    return LocWrapper.GetTranslation(REMOVE_AD_TERM);

                case ProductContentTypeEnum.Chest:
                    return chestData.title;

                case ProductContentTypeEnum.Currency:
                    return showCurrencySymbol ? $"{amountPrefix}{GetAmount().ToRoundedString()}<sprite=1>" : $"{amountPrefix}{GetAmount().ToRoundedString()}";

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return string.Empty;
        }

        public Sprite GetIcon()
        {
            var spriteLibrary = Settings.Get<SpriteLibrary>();

            switch (contentType)
            {
                case ProductContentTypeEnum.None:
                    break;

                case ProductContentTypeEnum.RemoveAd:
                    return spriteLibrary.GetSprite("no_ad");

                case ProductContentTypeEnum.Chest:
                    return null;

                case ProductContentTypeEnum.Currency:
                    return icon != null ? icon : spriteLibrary.GetSprite("gem");

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return null;
        }
    }
}