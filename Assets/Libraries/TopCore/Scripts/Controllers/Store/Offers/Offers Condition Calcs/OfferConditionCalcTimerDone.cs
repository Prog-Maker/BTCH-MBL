using UnityEngine;

namespace TopCore.Store
{
    [CreateAssetMenu(menuName = "Data/TopCore/Store/Offers/Calcs/OfferConditionCalcTimerDone")]
    public class OfferConditionCalcTimerDone : OfferConditionCalc
    {
        public override bool IsActive(OfferCheckPlaceName offerCheckPlace, StoreProductData storeProductData)
        {
            if (!IsNeedCheckInPlace(offerCheckPlace))
            {
                return false;
            }

            return storeProductData.IsTimerCompleted();
        }
    }
}