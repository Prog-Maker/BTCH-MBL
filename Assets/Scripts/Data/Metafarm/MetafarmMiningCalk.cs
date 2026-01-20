using System.Linq;
using TopCore;
using UnityEngine;

namespace StandaloneHumster.Assets.Scripts.Data.Bonuses
{
    [CreateAssetMenu(fileName = "MetafarmMiningCalk", menuName = "Data/Game/Metafarm/MetafarmMiningCalk")]
    public class MetafarmMiningCalk : UpgradeCalcBase
    {
        public CurrencyNameEnum currency;
        public CalculationsLibrary calculationsLibrary;
        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {

#if !UNITY_EDITOR
            calculationsLibrary = Settings.Get<CalculationsLibrary>();
#endif
            return calculationsLibrary.metafarmProgressionData.GetCoinsCount();
            //var miningRanks = calculationsLibrary.metafarmProgressionData.miningRanks;
            //var progression = miningRanks.FirstOrDefault(m => m.rank == Settings.Get<PlayerData>().rank);

            //return progression?.hksCoinsCount ?? 1;
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            return 0;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }
    }
}
