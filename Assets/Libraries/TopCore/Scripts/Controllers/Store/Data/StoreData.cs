using System;
using System.Linq;
using I2.Loc;
using NaughtyAttributes;
using TopCore;
using UnityEngine;
using UnityEngine.Serialization;

namespace TopCore.Store
{
    /// <summary>
    ///     Настройки магазина или оффера
    /// </summary>
    [CreateAssetMenu(menuName = "Data/TopCore/Store/StoreData")]
    public class StoreData : SaveableScriptable
    {
        public string storeId;
        public StoreCategory[] categories;
        public StoreProductData[] offers;
        public TabName[] tabNames;

        public string GetTabTitle(string tabId)
        {
            string tabName = tabNames.FirstOrDefault(t => t.tabId == tabId)?.tabTerm;
            if (string.IsNullOrEmpty(tabName))
            {
                throw new NullReferenceException($"Title for tagb {tabId} not found in StoreData");
            }
            return tabName;
        }
    }
    [Serializable]
    public class TabName
    {
        public string tabId;
        public LocalizedString tabTerm;
    }
    /// <summary>
    ///     Настройки категории магазина
    /// </summary>
    [Serializable]
    public class StoreCategory
    {
        public bool isActive = true;
        public string categoryId;
        public string tabId;
        public const string TITLE_TERM = "Store/CategoryTitle{0}";
        public const string DESCRIPTION_TERM = "Store/CategoryDescription{0}";
        public string title => LocWrapper.GetTranslation(string.Format(TITLE_TERM, categoryId)) ?? $"{string.Format(TITLE_TERM, categoryId)}";
        public string description => LocWrapper.GetTranslation(string.Format(DESCRIPTION_TERM, categoryId));
        public Color color = Color.white;
        public int columnCount = 3;
        public string categoryPrefabName;
        public bool isActiveOffers;
        [HideIf("isActiveOffers")] [AllowNesting] [Expandable] public StoreProductData[] products;
    }
}