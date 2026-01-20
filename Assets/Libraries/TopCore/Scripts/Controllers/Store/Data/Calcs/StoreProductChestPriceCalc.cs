using UnityEngine;

namespace StandaloneHumster
{
    [CreateAssetMenu(fileName = "StoreProductChestPriceCalc", menuName = "Data/Game/Store/Calcs/StoreProductChestPriceCalc")]
    public class StoreProductChestPriceCalc : StoreProductAmountCalc
    {
        public ChestType chestType;

        public override EBigInteger GetCount()
        {
            var calculationsLibrary = Settings.Get<CalculationsLibrary>();
            return calculationsLibrary.metafarmProgressionData.GetChestPrice(chestType);
        }
    }
}