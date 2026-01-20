using UnityEngine;

namespace TopCore.Store
{
    [CreateAssetMenu(fileName = "OfferData", menuName = "Data/Game/Store/Offers/OfferData")]
    public class OfferData : ScriptableObject
    {
        public bool showInOfferBox;
        public OfferConditionCalc addCondition;
        public OfferConditionCalc removeCondition;
        public OfferConditionCalc showCondition;
    }
}