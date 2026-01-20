using System;
using UnityEngine;

namespace TopCore.IAP
{
    [CreateAssetMenu(fileName = "ProductDescriptionList", menuName = "Data/ProductDescriptionList", order = 0)]
    public class ProductDescriptionList : ScriptableObject
    {
        [SerializeField] private ProductDescription[] _products;

        public int count => _products.Length;

        public ProductDescription this[int i]
        {
            get
            {
                if (i < 0 || i >= count)
                {
                    return null;
                }

                return _products[i];
            }
        }

        public ProductDescription GetProductDescriptionByID(AdapterKind adapterKind, string productID)
        {
            int index = FindByProductID(adapterKind, productID);

            return index < 0 ? null : _products[index];
        }

        public ProductDescription GetProductDescriptionByName(string productName)
        {
            int index = FindByProductName(productName);

            return index < 0 ? null : _products[index];
        }

        public string[] GetProductsIDs(AdapterKind adapterKind)
        {
            string[] result = new string[count];

            for (int i = 0; i < count; i++)
            {
                result[i] = this[i].GetProductID(adapterKind);
            }

            return result;
        }

        private int FindByProductID(AdapterKind adapterKind, string id)
        {
            return Array.FindIndex(_products, p => p.GetProductID(adapterKind) == id);
        }

        private int FindByProductName(string productName)
        {
            return Array.FindIndex(_products, p => p.prouductName == productName);
        }
    }
}