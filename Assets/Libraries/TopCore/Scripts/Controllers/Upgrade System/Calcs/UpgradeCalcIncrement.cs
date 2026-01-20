using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Upgrade/Algorithms/UpgradeCalcIncrement")]
    public class UpgradeCalcIncrement : UpgradeCalcBase
    {
        public override string hintText => "Увеличение исходного значения на определенное значение (int или float) за каждый уровень.";

        [Tooltip("Значение на которое будет увеличиваться параметр с каждым апгрейдом.")]
        [ShowIf("_isIntValue")] [AllowNesting] public int valueI;
        [ShowIf("_isFloatValue")] [AllowNesting] public float valueF;

        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            int result = args.initialValue;
            for (int i = 0; i < args.level - 1; i++)
            {
                result += valueI;
            }

            return result;
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            float result = args.initialValue;
            for (int i = 0; i < args.level - 1; i++)
            {
                result += valueF;
            }

            return result;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }
    }
}