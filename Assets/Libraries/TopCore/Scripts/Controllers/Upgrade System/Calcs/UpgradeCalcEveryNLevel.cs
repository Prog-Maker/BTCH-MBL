using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Upgrade/Algorithms/UpgradeCalcEveryNLevel")]
    public class UpgradeCalcEveryNLevel : UpgradeCalcBase
    {
        public int levelFrom;
        public int everyNLevel = 1;
        [ShowIf("_isIntValue")] [AllowNesting] public int incrementI;
        [ShowIf("_isFloatValue")] [AllowNesting] public float incrementF;
        public override string hintText => "Значение = +incrementT каждые everyNLevel уровня, начиная с levelFrom";

        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            if (args.level < levelFrom)
            {
                return args.initialValue;
            }

            float result = args.initialValue;
            for (int i = levelFrom; i <= args.level; i++)
            {
                if ((i - levelFrom) % everyNLevel == 0)
                {
                    result += incrementI;
                }
            }

            return Mathf.RoundToInt(result);
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            if (args.level < levelFrom)
            {
                return args.initialValue;
            }

            float result = args.initialValue;
            for (int i = levelFrom; i <= args.level; i++)
            {
                if ((i - levelFrom) % everyNLevel == 0)
                {
                    result += incrementF;
                }
            }
            return result;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }
    }
}