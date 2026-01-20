using UnityEngine;

namespace TopCore.Store
{
    [CreateAssetMenu(fileName = "BuyNoAds", menuName = "Data/TopCore/Store/Offers/Calcs/OfferConditionCalcBuyNoAds")]
    public class OfferConditionCalcBuyNoAds : OfferConditionCalc
    {
        public override bool IsActive(OfferCheckPlaceName offerCheckPlace, StoreProductData storeProductData)
        {
            if (!IsNeedCheckInPlace(offerCheckPlace))
            {
                return false;
            }

            bool isNoAdsPurchased = true;
            return isNoAdsPurchased;
        }
    }
}