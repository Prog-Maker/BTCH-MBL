using System;
using NaughtyAttributes;
using UnityEngine;
#if USE_I2_LOCALIZATION
using I2.Loc;

#endif

namespace TopCore
{
    [Serializable]
    public class CurrencyData
    {
        public CurrencyNameEnum currencyName;
        public CurrencyVariableType currencyVariableType;
        [AllowNesting] [ShowIf(nameof(currencyVariableType), CurrencyVariableType.Int)] public IntVariable currencyVariableI;
        [AllowNesting] [ShowIf(nameof(currencyVariableType), CurrencyVariableType.Long)] public LongVariable currencyVariableL;
        [AllowNesting] [ShowIf(nameof(currencyVariableType), CurrencyVariableType.BigInteger)] public BigIntegerVariable currencyVariableB;
        public string pickUpSound;
        public int tmpIconIndex;
        public Sprite currencyIcon;
#if USE_I2_LOCALIZATION
        public string title => LocalizationManager.GetTermTranslation($"Currencies/{currencyName}Title");
        public string description => LocalizationManager.GetTermTranslation($"Currencies/{currencyName}Desc");
#else
        public string title;
        public string description;
#endif

        public void SetValue(long value)
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    currencyVariableL.value = value;
                    break;

                case CurrencyVariableType.Int:
                    currencyVariableI.value = value;
                    break;

                
                case CurrencyVariableType.BigInteger:
                    currencyVariableB.value = value;
                    break;
            }
        }

        public void SetValue(EBigInteger value)
        {
            currencyVariableB.value = value;
        }

        public void SetMaxValue(long value)
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    currencyVariableL.maxValue = value;
                    break;

                case CurrencyVariableType.Int:
                    currencyVariableI.maxValue = value;
                    break;
            }
        }

        public void SetMaxValue(EBigInteger value)
        {
            currencyVariableB.maxValue = value;
        }

        public void AddValue(long value)
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    currencyVariableL.value += value;
                    break;

                case CurrencyVariableType.Int:
                    currencyVariableI.value += value;
                    break;
                case CurrencyVariableType.BigInteger:
                    currencyVariableB.value += value;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public void AddValue(EBigInteger value)
        {
            currencyVariableB.value += value;
        }

        public void ResetValue()
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    currencyVariableL.ResetValue();
                    break;

                case CurrencyVariableType.Int:
                    currencyVariableI.ResetValue();
                    break;

                case CurrencyVariableType.BigInteger:
                    currencyVariableB.ResetValue();
                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public bool HasEnoughtValue(long value)
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    return currencyVariableL.value >= value;

                case CurrencyVariableType.Int:
                    return currencyVariableI.value >= value;

                case CurrencyVariableType.BigInteger:
                    return currencyVariableB.value >= value;
            }

            return false;
        }

        public bool HasEnoughtValue(EBigInteger value)
        {
            if (currencyVariableType == CurrencyVariableType.BigInteger)
            {
                return currencyVariableB.value >= value;
            }

            return false;
        }

        public T GetValue<T>()
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    return (T)(object)currencyVariableL.value;

                case CurrencyVariableType.Int:
                    return (T)(object)currencyVariableI.value;

                case CurrencyVariableType.BigInteger:
                    return (T)(object)currencyVariableB.value;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public T GetMaxValue<T>()
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    return (T)(object)currencyVariableL.maxValue;

                case CurrencyVariableType.Int:
                    return (T)(object)currencyVariableI.maxValue;

                case CurrencyVariableType.BigInteger:
                    return (T)(object)currencyVariableB.maxValue;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }
    }
}