// ReSharper disable UnusedMember.Global

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using JetBrains.Annotations;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     BaseUpgradeData v.1.0.1 | 19.01.2024
    ///     Базовый класс для апгрейдов
    /// </summary>
    /// History
    /// v.1.0.1 [02.02.2024] - добавил проверку на дефайн USE_I2_LOCALIZATION
    /// v.1.0.2 [01.03.2024] - добавил метод HasValue
    /// </summary>
    public class BaseUpgradeData<T> : SaveableScriptable where T : struct
    {
        #region Inner Classes

        [Serializable]
        public class UpgradeParams
        {
            public T name;

            public UpgradeValueType valueType;
            [ShowIf("_isIntValue")] [AllowNesting] public int initialValueI;
            [ShowIf("_isFloatValue")] [AllowNesting] public float initialValueF;
            [ShowIf("_isBoolValue")] [AllowNesting] public bool initialValueB;
            public bool showInStats;
            [ShowIf("showInStats")] [AllowNesting] public string displayLabel;
            [ShowIf("showInStats")] [AllowNesting] public Sprite icon;

#if USE_VOODOO_SAUCE
    [HideIf("calculatedValue")] [AllowNesting] public string remoteValue;
#endif
            public UpgradeCalcBase algorithm;

            // ReSharper disable once InconsistentNaming
            [UsedImplicitly] private bool _isIntValue => valueType == UpgradeValueType.Int;

            // ReSharper disable once InconsistentNaming
            [UsedImplicitly] private bool _isFloatValue => valueType == UpgradeValueType.Float;

            // ReSharper disable once InconsistentNaming
            [UsedImplicitly] private bool _isBoolValue => valueType == UpgradeValueType.Bool;
        }

        #endregion Inner Classes

        public int initialLevel = 1;
        public int levelsCount = -1;

        public UpgradeParams[] upgradeParams;

        public bool isMaxUpgrade => IsMaxUpgrade();
        public int level => _level;
        public int price => GetPrice();

        [NonSerialized] [SaveableField("current_level")] protected int _level = -1;

        public void Upgrade()
        {
            _level++;
            if (levelsCount > 0 && _level > levelsCount)
            {
                _level = levelsCount;
            }

            Save();
        }

        public void UpgradeMax()
        {
            _level = levelsCount;
            if (levelsCount > 0 && _level > levelsCount)
            {
                _level = levelsCount;
            }

            Save();
        }

        public bool HasValue(T paramName)
        {
            return upgradeParams.Any(p => p.name.Equals(paramName));
        }

        public T2 GetValue<T2>(T paramName)
        {
            return GetParamValue<T2>(paramName, false);
        }

        public T2 GetNextValue<T2>(T paramName)
        {
            return GetParamValue<T2>(paramName, true);
        }

        public virtual StatsDisplayItem[] GetDisplayStats()
        {
            var stats = new List<StatsDisplayItem>();

            foreach (var upgradeParam in upgradeParams)
            {
                if (!upgradeParam.showInStats)
                {
                    continue;
                }

                var stat = new StatsDisplayItem
                {
                    statName = (int)(object)upgradeParam.name,
#if USE_I2_LOCALIZATION
                    title = upgradeParam.displayLabel.Contains('/') ? I2.Loc.LocalizationManager.GetTermTranslation(upgradeParam.displayLabel) : upgradeParam.displayLabel,
#else
                    title = upgradeParam.displayLabel,
#endif
                    iconSprite = upgradeParam.icon,
                    currentValue = GetDisplayValue(upgradeParam.name, false),
                    nextValue = GetDisplayValue(upgradeParam.name, true),
                    differenceValue = GetDifferenceValue(upgradeParam.name)
                };
                stats.Add(stat);
            }

            return stats.ToArray();
        }

        public bool IsValueEqualType(T paramName, UpgradeValueType upgradeValueType)
        {
            var upgradeParam = upgradeParams.FirstOrDefault(p => p.name.Equals(paramName));
            if (upgradeParam == null)
            {
                throw new NullReferenceException($"Can't find param {paramName} in {name}");
            }

            return upgradeParam.valueType == upgradeValueType;
        }

        #region Private Methods

        protected override void Initialize()
        {
            if (_level == -1)
            {
                _level = initialLevel;
                Save();
            }
        }

        private bool IsMaxUpgrade()
        {
            if (levelsCount < 0)
            {
                return false;
            }

            //Debug.Log($"IsMaxUpgrade: name = {name} _level = {_level} levelsCount = {levelsCount} max = {_level >= levelsCount - 1}");
            return _level >= levelsCount - 1;
        }

        protected virtual int GetPrice()
        {
            return 0;
        }

        private T2 GetParamValue<T2>(T paramName, bool nextLevelValue)
        {
            var upgradeParam = upgradeParams.FirstOrDefault(p => p.name.Equals(paramName));
            if (upgradeParam == null)
            {
                throw new NullReferenceException($"Upgrade param {paramName} not found in {name}.");
            }

            int lvl = nextLevelValue ? _level + 1 : _level;
            T2 result = default;
            if (upgradeParam.algorithm == null)
            {
                return result switch
                {
                    int => (T2)(object)upgradeParam.initialValueI,
                    float => (T2)(object)upgradeParam.initialValueF,
                    bool => (T2)(object)upgradeParam.initialValueB,
                    _ => default
                };
            }

            return result switch
            {
                int => (T2)(object)upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<int>(lvl, levelsCount, upgradeParam.initialValueI)),
                float => (T2)(object)upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<float>(lvl, levelsCount, upgradeParam.initialValueF)),
                bool => (T2)(object)upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<bool>(lvl, levelsCount, upgradeParam.initialValueB)),
                _ => default
            };
        }

        private string GetDisplayValue(T paramName, bool nextLevelValue)
        {
            var upgradeParam = upgradeParams.FirstOrDefault(p => p.name.Equals(paramName));
            if (upgradeParam == null)
            {
                throw new NullReferenceException($"Upgrade param {paramName} not found in {name}.");
            }

            int lvl = nextLevelValue ? _level + 1 : _level;
            if (upgradeParam.algorithm == null)
            {
                switch (upgradeParam.valueType)
                {
                    case UpgradeValueType.None:
                        break;

                    case UpgradeValueType.Int:
                        int curValueI = upgradeParam.initialValueI;
                        return curValueI.ToString();

                    case UpgradeValueType.Float:
                        float curValueF = upgradeParam.initialValueF;
                        return Math.Round(curValueF, 2).ToString(CultureInfo.InvariantCulture);

                    case UpgradeValueType.Bool:
                        break;
                }
            }

            switch (upgradeParam.algorithm.valueType)
            {
                case UpgradeValueType.None:
                    break;

                case UpgradeValueType.Int:
                    int curValueI = upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<int>(lvl, levelsCount, upgradeParam.initialValueI));
                    return curValueI.ToString();

                case UpgradeValueType.Float:
                    float curValueF = upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<float>(lvl, levelsCount, upgradeParam.initialValueF));
                    return Math.Round(curValueF, 2).ToString(CultureInfo.InvariantCulture);

                case UpgradeValueType.Bool:
                    break;
            }

            return string.Empty;
        }

        private string GetDifferenceValue(T paramName)
        {
            var upgradeParam = upgradeParams.FirstOrDefault(p => p.name.Equals(paramName));
            if (upgradeParam == null)
            {
                throw new NullReferenceException($"Upgrade param {paramName} not found in {name}.");
            }

            if (levelsCount > 0 && _level + 1 >= levelsCount)
            {
                return string.Empty;
            }

            if (upgradeParam.algorithm == null)
            {
                return "0";
            }
            switch (upgradeParam.algorithm.valueType)
            {
                case UpgradeValueType.None:
                    break;

                case UpgradeValueType.Int:
                    int curValueI = upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<int>(_level, levelsCount, upgradeParam.initialValueI));
                    int nextValueI = upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<int>(_level + 1, levelsCount, upgradeParam.initialValueI));
                    return (nextValueI - curValueI).ToString();

                case UpgradeValueType.Float:
                    float curValueF = upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<float>(_level, levelsCount, upgradeParam.initialValueF));
                    float nextValueF = upgradeParam.algorithm.GetValue(new UpgradeCalcBase.UpgradeCalcArgs<float>(_level + 1, levelsCount, upgradeParam.initialValueF));
                    return Math.Round(curValueF - nextValueF, 2).ToString(CultureInfo.InvariantCulture);

                case UpgradeValueType.Bool:
                    break;
            }

            return string.Empty;
        }

        #endregion Private Methods
    }
}