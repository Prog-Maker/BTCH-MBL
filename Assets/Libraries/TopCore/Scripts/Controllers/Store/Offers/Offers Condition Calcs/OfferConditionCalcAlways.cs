using UnityEngine;

namespace TopCore.Store
{
    [CreateAssetMenu(menuName = "Data/TopCore/Store/Offers/Calcs/OfferConditionCalcAlways")]
    public class OfferConditionCalcAlways : OfferConditionCalc
    {
        public override bool IsActive(OfferCheckPlaceName offerCheckPlace, StoreProductData storeProductData)
        {
            //Debug.Log($"OfferConditionCalcAlways: name = {name} IsActive offerCheckPlace = {offerCheckPlace} checkPlaces = {checkPlaces}");
            if (!IsNeedCheckInPlace(offerCheckPlace))
            {
                return false;
            }

            return true;
        }
    }
}