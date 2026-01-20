using UnityEngine;

namespace TopCore.Store
{
    [CreateAssetMenu(fileName = "PlayerSpendingType", menuName = "Data/TopCore/Store/Offers/Calcs/Player Spending Type")]
    public class OfferConditionCalcPlayerSpendingType : OfferConditionCalc
    {
        public override bool IsActive(OfferCheckPlaceName offerCheckPlace, StoreProductData storeProductData)
        {
            if (!IsNeedCheckInPlace(offerCheckPlace))
            {
                return false;
            }

            return CheckPlayerSpendingType();
        }
    }
}