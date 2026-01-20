// ReSharper disable UnusedMember.Global

using System;
using JetBrains.Annotations;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     UpgradeCalcBase v.1.0.0 | 19.01.2024
    ///     Базовый класс для вычисления параметров апгреда.
    ///     На основе его создаем нужные нам алгоритмы изменения параметров апгрейда при увеличении уровня.
    /// </summary>
    public abstract class UpgradeCalcBase : ScriptableObject
    {
        #region Inner Classes

        public struct UpgradeCalcArgs<T>
        {
            public int level;
            public int maxLevel;
            public T initialValue;

            public UpgradeCalcArgs(int level, int maxLevel, T initialValue)
            {
                this.level = level;
                this.maxLevel = maxLevel;
                this.initialValue = initialValue;
            }
        }

        #endregion Inner Classes

        public virtual string hintText => "Hint text";

        public UpgradeValueType valueType;

        // ReSharper disable once InconsistentNaming
        [UsedImplicitly] protected bool _isIntValue => valueType == UpgradeValueType.Int;

        // ReSharper disable once InconsistentNaming
        [UsedImplicitly] protected bool _isFloatValue => valueType == UpgradeValueType.Float;

        // ReSharper disable once InconsistentNaming
        [UsedImplicitly] protected bool _isBoolValue => valueType == UpgradeValueType.Bool;

        public T GetValue<T>(UpgradeCalcArgs<T> args)
        {
            if (args.level <= 0)
            {
                return default;
            }

            switch (valueType)
            {
                case UpgradeValueType.Int:
                    return (T)(object)GetIntValue((UpgradeCalcArgs<int>)(object)args);

                case UpgradeValueType.Float:
                    return (T)(object)GetFloatValue((UpgradeCalcArgs<float>)(object)args);

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        protected abstract int GetIntValue(UpgradeCalcArgs<int> args);

        protected abstract float GetFloatValue(UpgradeCalcArgs<float> args);

        protected abstract bool GetBoolValue(UpgradeCalcArgs<bool> args);
    }
}