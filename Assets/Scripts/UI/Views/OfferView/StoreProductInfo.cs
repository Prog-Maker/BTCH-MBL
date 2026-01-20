using System;
using System.Collections.Generic;
using TopCore.Store;
using UnityEngine;

namespace TopCore.UI
{
    public class StoreProductInfo
    {
        #region Inner Classes

        [Serializable]
        public class ProductContentItem
        {
            public ProductContentTypeEnum contentType;
            public string label;
            public Sprite icon;

            public ProductContentItem( ProductContentTypeEnum aContentType, string aLabel, Sprite aIcon)
            {
                contentType = aContentType;
                label = aLabel;
                icon = aIcon;
            }
        }
        #endregion Inner Classes

        public string storeProductId;
        public Sprite background;
        public Sprite icon;
        public bool showViewOnClick;
        public Dictionary<PropertyNameEnum, string> properties = new();
        //public Dictionary<string, Sprite> content = new();
        public List<ProductContentItem> content = new();
    }

    public enum PropertyNameEnum
    {
        None = 0,
        Title = 1,
        Label = 2,
        Reward = 3,
        Timer = 4,
        DiscountPercent = 5,
        DiscountPrice = 6,
        RemoveAds = 7,
        Price = 8,
        FakeTimer = 9,
        ClaimCount = 10,
        ButtonAd = 11,
        ButtonClaim = 12,
    }
}