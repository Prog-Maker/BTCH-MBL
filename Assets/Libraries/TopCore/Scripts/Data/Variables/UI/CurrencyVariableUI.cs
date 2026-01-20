using System;
using System.Collections.Generic;
using DG.Tweening;
using NaughtyAttributes;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TopCore
{
    public class CurrencyVariableUI : MonoBehaviour
    {
        private const float CHANGE_DURATION = 0.3f;

        public CurrencyNameEnum currencyName;
        public CurrencyVariableType currencyVariableType;
        [ShowIf(nameof(currencyVariableType), CurrencyVariableType.Int)] public IntVariable intVariable;
        [ShowIf(nameof(currencyVariableType), CurrencyVariableType.Long)] public LongVariable longVariable;
        [ShowIf(nameof(currencyVariableType), CurrencyVariableType.BigInteger)] public BigIntegerVariable bigIntegerVariable;
        public bool hasIcon = true;
        [ShowIf(nameof(hasIcon))] public Image icon;
        public bool hasText;
        [ShowIf(nameof(hasText))] public bool rounded;
        [ShowIf(nameof(hasText))] public TMP_Text countText;
        [ShowIf(nameof(hasText))] public bool showMaxValue;
        [ShowIf(nameof(hasText))] public bool showIcon;
        [ShowIf(nameof(hasText))] public string textFormat;
        [ShowIf(nameof(hasText))] public string textPrefix;
        public bool hasProgress;
        [ShowIf(nameof(hasProgress))] public Image progressImage;
        [ShowIf(nameof(showIntMaxValue))] public int intMaxValue;
        [ShowIf(nameof(showLongMaxValue))] public long longMaxValue;
        [ShowIf(nameof(showBigIntegerMaxValue))] public EBigInteger bigIntegerMaxValue;

        private bool showIntMaxValue => hasProgress && currencyVariableType == CurrencyVariableType.Int;
        private bool showLongMaxValue => hasProgress && currencyVariableType == CurrencyVariableType.Int;
        private bool showBigIntegerMaxValue => hasProgress && currencyVariableType == CurrencyVariableType.Int;

        private void OnEnable()
        {
            AddListeners();
            UpdateUI();
        }

        private void OnDisable()
        {
            RemoveListeners();
        }

        public void SetMaxValue(EBigInteger value)
        {
            bigIntegerMaxValue = value;
        }

        public void SetCurrencyVariable(IntVariable variable)
        {
            RemoveListeners();
            intVariable = variable;
            currencyVariableType = CurrencyVariableType.Int;
            AddListeners();
            UpdateUI();
        }

        public void SetCurrencyVariable(LongVariable variable)
        {
            RemoveListeners();
            longVariable = variable;
            currencyVariableType = CurrencyVariableType.Long;
            AddListeners();
            UpdateUI();
        }

        public void SetCurrencyVariable(BigIntegerVariable variable)
        {
            RemoveListeners();
            bigIntegerVariable = variable;
            currencyVariableType = CurrencyVariableType.BigInteger;
            AddListeners();
            UpdateUI();
        }

        public void SetMaxValue(long value)
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    longMaxValue = value;
                    break;

                case CurrencyVariableType.Int:
                    intMaxValue = (int)value;
                    break;
            }
        }

        protected virtual void UpdateUI()
        {
            if (!GameWallet.isInitialized)
            {
                return;
            }
            if (hasText)
            {
                UpdateText();
            }

            if (hasProgress)
            {
                UpdateProgress();
            }
        }

        private void AddListeners()
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    longVariable.EventDataChanged += UpdateUI;
                    break;

                case CurrencyVariableType.Int:
                    intVariable.EventDataChanged += UpdateUI;
                    break;

                case CurrencyVariableType.BigInteger:
                    if (bigIntegerVariable != null)
                    {
                        bigIntegerVariable.EventDataChanged += UpdateUI;
                    }

                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void RemoveListeners()
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    longVariable.EventDataChanged -= UpdateUI;
                    break;

                case CurrencyVariableType.Int:
                    intVariable.EventDataChanged -= UpdateUI;
                    break;

                case CurrencyVariableType.BigInteger:
                    if (bigIntegerVariable != null)
                    {
                        bigIntegerVariable.EventDataChanged -= UpdateUI;
                    }

                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public T GetVariableValue<T>()
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    return (T)(object)longVariable.value;

                case CurrencyVariableType.Int:
                    return (T)(object)intVariable.value;

                case CurrencyVariableType.BigInteger:
                    return (T)(object)bigIntegerVariable.value;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        #region Event Handlers

        private void UpdateText()
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    countText.text = rounded ? longVariable.value.Round() : longVariable.value.ToString();
                    break;

                case CurrencyVariableType.Int:
                    countText.text = rounded ? intVariable.value.Round() : intVariable.value.ToString();
                    break;

                case CurrencyVariableType.BigInteger:
                    if (bigIntegerVariable)
                    {
                        countText.text = GetBigIntegerText();
                    }

                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }

            return;

            string GetBigIntegerText()
            {
                string valueText = rounded ? bigIntegerVariable.value.ToRoundedString() : bigIntegerVariable.value.ToString();
                string maxValueText = rounded ? bigIntegerVariable.maxValue.ToRoundedString() : bigIntegerVariable.maxValue.ToString();
                string text = textFormat;
                if (text == string.Empty)
                {
                    return $"{textPrefix}{valueText}";
                }
                var textParams = new List<object>();
                if (showIcon)
                {
                    textParams.Add(GameWallet.GetCurrencyIconIndex(currencyName).ToString());
                }
                textParams.Add(valueText);
                if (showMaxValue)
                {
                    textParams.Add(maxValueText);
                }
                text = string.Format(text, textParams.ToArray());
                return $"{textPrefix}{text}";
            }

        }

        private void UpdateProgress()
        {
            switch (currencyVariableType)
            {
                case CurrencyVariableType.Long:
                    float fillAmountLong = (float)longVariable.value / longMaxValue;
                    progressImage.DOFillAmount(fillAmountLong, CHANGE_DURATION).SetEase(Ease.InSine);
                    break;

                case CurrencyVariableType.Int:
                    float fillAmountInt = (float)intVariable.value / intMaxValue;
                    progressImage.DOFillAmount(fillAmountInt, CHANGE_DURATION).SetEase(Ease.InSine);
                    break;

                case CurrencyVariableType.BigInteger:
                    if (bigIntegerVariable)
                    {
                        float fillAmountBigInt = bigIntegerMaxValue.value == 0 ? 0f : bigIntegerVariable.value.DivideAndToFloat(bigIntegerMaxValue);
                        progressImage.DOFillAmount(fillAmountBigInt, CHANGE_DURATION).SetEase(Ease.InSine);
                    }

                    break;

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        #endregion Event Handlers
    }
}