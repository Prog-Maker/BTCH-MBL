using TopCore;
using UnityEngine;

namespace StandaloneHumster.Assets.Scripts.Data.Bonuses
{
    [CreateAssetMenu(fileName = "CardBonusSpeedCalc", menuName = "Data/Game/Bonus/CardBonusSpeedCalc")]
    public class CardBonusSpeedCalc : UpgradeCalcBase
    {
        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            var calcLibrary = Settings.Get<CalculationsLibrary>();
            var progression = calcLibrary.GetBonusProgressions(CardBonusType.GenerationSpeed);

            return progression.GetMultiplicationValueForLevel(args.level);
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
