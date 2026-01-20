using System;
using UnityEngine;
using UnityEngine.UI;

namespace StandaloneHumster
{
    public class ResourceProgressBar : MonoBehaviour
    {
        public Image progressImage;
        private EBigInteger _minValue;
        private EBigInteger _maxValue;

        public void UpdateValues(EBigInteger minValue, EBigInteger maxValue)
        {
            _minValue = minValue;
            _maxValue = maxValue;
        }

        public void UpdateProgress(EBigInteger value)
        {
            progressImage.fillAmount = CalculateProgress(_minValue, _maxValue, value);
        }
        //private float CalculateProgress(EBigInteger min, EBigInteger max, EBigInteger value)
        //{
        //    if (min == max)
        //    {
        //        throw new ArgumentException("Начальное и конечное значения не могут быть одинаковыми.");
        //    }
    
        //    return (value - min) / (max - min);
        //}

        private float CalculateProgress(EBigInteger min, EBigInteger max, EBigInteger value)
        {
            if (min == max)
            {
                throw new ArgumentException("The start and end values cannot be the equal.");
            }

            var range = max - min;
            var progressValue = value - min;

            float progress = progressValue.DivideAndToFloat(range.value);
            //Debug.Log($"min = {min} max = {max} value = {value} progress = {progress}");
            return progress;
        }
    }
}
