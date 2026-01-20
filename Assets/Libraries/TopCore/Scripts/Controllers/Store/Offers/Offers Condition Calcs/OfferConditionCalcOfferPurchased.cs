using Anthill.Inject;
using TopCore;
using UnityEngine;

namespace TopCore.Store
{
    [CreateAssetMenu(fileName = "OfferConditionCalcOfferPurchased", menuName = "Data/TopCore/Store/Offers/Calcs/Offer Purchased")]
    public class OfferConditionCalcOfferPurchased : OfferConditionCalc
    {
        public string[] offersIds;

        [Inject] private Game _game;

        //Active = deactivate for deactivators!!!!!
        public override bool IsActive(OfferCheckPlaceName offerCheckPlace, StoreProductData storeProductData)
        {
            if (!IsNeedCheckInPlace(offerCheckPlace))
            {
                return false;
            }

            if (_game == null)
            {
                AntInject.Inject(this);
            }

            return false;
            //return offersIds.Contains(Menu.Get<StoreController>().lastPurchasedProductId);
        }
    }
}