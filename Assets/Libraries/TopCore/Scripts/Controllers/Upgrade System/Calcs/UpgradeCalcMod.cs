using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Upgrade/Algorithms/UpgradeCalcMod")]
    public class UpgradeCalcMod : UpgradeCalcBase
    {
        public override string hintText => "Увеличение исходного значения =  base * mod ^ level";

        [Tooltip("Значение модификатора.")]
        public float mod;

        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            int result = Mathf.RoundToInt(args.initialValue * Mathf.Pow(mod, args.level - 1));
            return result;
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            float result = args.initialValue * Mathf.Pow(mod, args.level - 1);
            return result;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }
    }
}