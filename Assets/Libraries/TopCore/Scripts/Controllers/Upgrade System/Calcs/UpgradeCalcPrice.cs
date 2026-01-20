using System;
using System.Linq;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Upgrade/Algorithms/UpgradeCalcPrice")]
    public class UpgradeCalcPrice : UpgradeCalcBase
    {
        [Serializable]
        public class LevelValue
        {
            public int level;
            public int value;
        }

        public LevelValue[] levelValues;
        public float priceDelta;
        public float priceMod;

        protected override int GetIntValue(UpgradeCalcArgs<int> args)
        {
            var levelValue = levelValues.FirstOrDefault(v => v.level == args.level);
            if (levelValue != null)
            {
                return levelValue.value;
            }

            int value = Mathf.RoundToInt(priceDelta * (float)Math.Pow(args.level, priceMod));
            return value;
        }

        protected override float GetFloatValue(UpgradeCalcArgs<float> args)
        {
            throw new NotImplementedException();
        }

        protected override bool GetBoolValue(UpgradeCalcArgs<bool> args)
        {
            return false;
        }

    }
}