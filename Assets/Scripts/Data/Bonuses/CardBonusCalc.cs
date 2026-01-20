using TopCore;
using UnityEngine;

namespace StandaloneHumster.Assets.Scripts.Data.Bonuses
{
    [CreateAssetMenu(fileName = "CardBonusCalc", menuName = "Data/Game/Bonus/CardBonusCalc")]
    public class CardBonusCalc : UpgradeCalcBase
    {
        public CardBonusType cardBonusType;
        public BonusModifierType modifierType;
        public CalculationsLibrary calculationsLibrary;
        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            if (modifierType == BonusModifierType.Multiplication)
            {
#if !UNITY_EDITOR
                calculationsLibrary = Settings.Get<CalculationsLibrary>();
#endif
                var progression = calculationsLibrary.GetBonusProgressions(cardBonusType);

                return progression.GetMultiplicationValueForLevel(args.level);
            }

            return 0;
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            if (modifierType == BonusModifierType.Percent)
            {
#if !UNITY_EDITOR
                calculationsLibrary = Settings.Get<CalculationsLibrary>();
#endif
                var progression = calculationsLibrary.GetBonusProgressions(cardBonusType);
                return progression.GetPercenValueForLevel(args.level);
            }

            return 0;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }
    }
}
