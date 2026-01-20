#if IAP_WRAPPER
using UnityEngine.Purchasing;
#endif

namespace TopCore
{
    public class LocalValidator : IIAPValidator
    {
        public bool isDeferredConfirmPurchase => false;
#if IAP_WRAPPER && !UNITY_EDITOR
        private readonly CrossPlatformValidator _validator;
#endif

        public LocalValidator()
        {
#if UNITY_EDITOR
#elif IAP_WRAPPER && (UNITY_ANDROID || UNITY_IOS)
            _validator = new CrossPlatformValidator(GooglePlayTangle.Data(), AppleTangle.Data(), Application.identifier);
#endif
        }

#if IAP_WRAPPER
        public void Validate(Product product, Action<Product, bool> feedbackResult)
        {
#if UNITY_EDITOR
            feedbackResult(product, true);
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

            feedbackResult(product, result);
#endif
    }
#endif
    }
}