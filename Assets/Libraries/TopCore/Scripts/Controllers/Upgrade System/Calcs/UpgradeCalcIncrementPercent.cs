using System;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(fileName = "UpgradeCalcIncrementPercent", menuName = "Data/TopCore/Upgrade/Algorithms/UpgradeCalcIncrementPercent")]
    public class UpgradeCalcIncrementPercent : UpgradeCalcBase
    {
        public override string hintText => "Увеличение исходного значения на определенный процент за каждый уровень.";

        [Tooltip("Процент на который будет увеличиваться параметр с каждым апгрейдом.")]
        [ShowIf("_isIntValue")] [AllowNesting] public int percentI;
        [ShowIf("_isFloatValue")] [AllowNesting] public float percentF;

        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            float result = args.initialValue;

            for (int i = 0; i < args.level - 1; i++)
            {
                result += result * ((float)percentI / 100);
            }

            return Mathf.RoundToInt(result);
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            float result = args.initialValue;

            for (int i = 0; i < args.level - 1; i++)
            {
                result += result * (percentF / 100);
            }

            return result;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }
    }
}