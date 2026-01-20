using System;
using UnityEngine;
using UnityEngine.Serialization;

namespace TopCore.IAP
{
	[Serializable]
	public class ProductDescription  
	{
		[FormerlySerializedAs("ProuductName")]
        [Header("Main")]
		public string prouductName;
		[FormerlySerializedAs("Kind")] public ProductKind kind;
		[FormerlySerializedAs("IDs")] public ProductStoreID[] productIds;


		public string GetProductID(AdapterKind adapterKind)
		{
			int index = Array.FindIndex(productIds, id => id.adapterKind == adapterKind);

			if (index < 0)
			{
				return string.Empty;
			}
			else
			{
#if UNITY_ANDROID
				return productIds[index].productID;
#elif UNITY_IOS
				return productIds[index].iosProudctID;
#else
				return productIds[index].productID;
#endif
			}
		}
	}
}