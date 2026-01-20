using System;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Upgrade/Algorithms/UpgradeCalcStepped")]
    public class UpgradeCalcStepped : UpgradeCalcBase
    {
        #region Inner Classes

        [Serializable]
        public class LevelValueF
        {
            public int level;
            public float value;
        }

        [Serializable]
        public class LevelValueI
        {
            public int level;
            public int value;
        }

        #endregion Inner Classes

        [ShowIf("_isIntValue")] [AllowNesting] public LevelValueI[] levelValuesI;
        [ShowIf("_isFloatValue")] [AllowNesting] public LevelValueF[] levelValuesF;
        public float cardDelta;
        public float levelStep;

        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            var levelValue = levelValuesI.FirstOrDefault(v => v.level == args.level);
            if (levelValue != null)
            {
                return levelValue.value;
            }

            int value = 0;
            for (int i = 0; i <= args.level; i++)
            {
                value += Mathf.RoundToInt(cardDelta * Mathf.Ceil(i / levelStep));
            }

            return value;
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            var levelValue = levelValuesF.FirstOrDefault(v => v.level == args.level);
            if (levelValue != null)
            {
                return levelValue.value;
            }

            int value = 0;
            for (int i = 0; i <= args.level; i++)
            {
                value += Mathf.RoundToInt(cardDelta * Mathf.Ceil(i / levelStep));
            }

            return value;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }
    }
}