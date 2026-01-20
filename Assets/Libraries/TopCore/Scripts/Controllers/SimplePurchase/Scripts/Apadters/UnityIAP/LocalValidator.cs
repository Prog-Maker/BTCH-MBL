#if SIMPLE_PURCHASE_UNITY
	using UnityEngine;
	using UnityEngine.Purchasing;
	using UnityEngine.Purchasing.Security;
#endif


namespace TopCore.IAP
{
	public class LocalValidator : IIAPValidator
	{
		public bool IsDeferredConfirmPurchase => false;
#if SIMPLE_PURCHASE_UNITY
		private readonly CrossPlatformValidator _validator;
#endif

		public LocalValidator()
		{
#if SIMPLE_PURCHASE_UNITY
	#if UNITY_EDITOR
	#elif UNITY_ANDROID || UNITY_IOS
			// GooglePlayTangle and AppleTangle is generated. You need to generate them in In-App purchases settings
            _validator = new CrossPlatformValidator(GooglePlayTangle.Data(), AppleTangle.Data(), Application.identifier);
	#endif
#endif
		}

#if SIMPLE_PURCHASE_UNITY
		public void Validate(Product product, System.Action<Product, bool, PurchaseEventArgs> feedbackResult, PurchaseEventArgs args)
		{
	#if UNITY_EDITOR
			feedbackResult(product, true, args);
	#else
			bool result = false;
			try
			{
				_validator.Validate(product.receipt);

				result = true;
			}
			catch (IAPSecurityException e)
			{
				Debug.LogErrorFormat("[IAP]: validation exception [{0}]", e.Message);
			}

			feedbackResult(product, result, args);
	#endif
		}
#endif
	}
}