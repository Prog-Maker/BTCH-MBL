using System.Collections;
using System.Collections.Generic;
using NaughtyAttributes;
using UnityEngine;

namespace StandaloneHumster
{
    public class AdvancedProgressBarTest : MonoBehaviour
    {
        public AdvancedProgressBar advancedProgressBar;
        public int maxValue;
        private int _value;

        [Button]
        public void Init()
        {
            advancedProgressBar.Prepare(maxValue);
            _value = 0;
        }
        [Button]
        public void PlusValue()
        {
            _value++;
            if (_value >= maxValue)
            {
                _value = maxValue;
            }
            advancedProgressBar.SetValue(_value, 2);
        }
        [Button]
        public void MinusValue()
        {
            _value--;
            if (_value < 0)
            {
                _value = 0;
            }
            advancedProgressBar.SetValue(_value, 3);
        }
    }
}
