#if SIMPLE_PURCHASE_UNITY
	using System;
	using UnityEngine.Purchasing;
#endif

namespace TopCore.IAP
{
	public interface IIAPValidator
	{
		public bool IsDeferredConfirmPurchase { get; }

#if SIMPLE_PURCHASE_UNITY
		void Validate(Product product, Action<Product, bool, PurchaseEventArgs> feedback, PurchaseEventArgs args);
#endif
	}
}