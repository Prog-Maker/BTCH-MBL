using UnityEngine.Serialization;

namespace TopCore.IAP
{
	[System.Serializable]
	public class ProductStoreID
	{
		[FormerlySerializedAs("AdapterKind")] public AdapterKind adapterKind;
		[FormerlySerializedAs("ProductID")] public string productID;
		[FormerlySerializedAs("IOSProudctID")] public string iosProudctID;
	}
}