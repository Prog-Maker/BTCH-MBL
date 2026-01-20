using System;
using System.Linq;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Upgrade/Algorithms/UpgradeCalcStats")]
    public class UpgradeCalcStats : UpgradeCalcBase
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
        public float startStat;
        public float endStat;
        public int levels;

        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            var levelValue = levelValuesI.FirstOrDefault(v => v.level == args.level);
            if (levelValue != null)
            {
                return levelValue.value;
            }

            float value = startStat + (float)Math.Sin(args.level * Math.PI / (2f * levels)) * (endStat - startStat);
            return Mathf.RoundToInt(value);
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            var levelValue = levelValuesF.FirstOrDefault(v => v.level == args.level);
            if (levelValue != null)
            {
                return levelValue.value;
            }

            float value = startStat + (float)Math.Sin(args.level * Math.PI / (2f * levels)) * (endStat - startStat);
            return value;
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }


    }
}