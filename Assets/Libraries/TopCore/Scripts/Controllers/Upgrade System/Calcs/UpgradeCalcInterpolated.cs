using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Upgrade/Algorithms/UpgradeCalcInterpolated")]
    public class UpgradeCalcInterpolated : UpgradeCalcBase
    {
        [ShowIf("_isIntValue")] [AllowNesting] public Vector2Int minMaxValuesI;
        [ShowIf("_isFloatValue")] [AllowNesting] public Vector2 minMaxValuesF;
        public AnimationCurve curve;

        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            int levelsCount = args.maxLevel;
            float time = (float)args.level / levelsCount;

            float value = curve.Evaluate(time);
            float result = Mathf.Lerp(minMaxValuesI.x, minMaxValuesI.y, value);
            //Debug.Log($"UpgradeCalcInterpolated: level = {level} value = {value} result = {result} minMaxValues.x = {minMaxValues.x} minMaxValues.y = {minMaxValues.y}");
            return Mathf.RoundToInt(result);
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            int levelsCount = args.maxLevel;
            float time = (float)args.level / levelsCount;

            float value = curve.Evaluate(time);
            float result = Mathf.Lerp(minMaxValuesF.x, minMaxValuesF.y, value);
            //Debug.Log($"UpgradeCalcInterpolated: level = {level} value = {value} result = {result} minMaxValues.x = {minMaxValues.x} minMaxValues.y = {minMaxValues.y}");
            return result;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }
    }
}