using System;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Variables/BigIntegerVariable")]
    public class BigIntegerVariable : SaveableScriptable
    {
        public bool hasMaxValue;
        [AllowNesting] [ShowIf("hasMaxValue")] public EBigInteger maxValue;
        public EBigInteger initialValue;

        [NonSerialized] [SaveableField("value")] private EBigInteger _value;
        [NonSerialized] [SaveableField("last_update_time")] private DateTime _lastUpdateTime;

        public EBigInteger value
        {
            get => _value;
            set
            {
                if (hasMaxValue && value > maxValue)
                {
                    if (_value != maxValue)
                    {
                        _value = maxValue;
                        CallDataChangedEvent();
                        Save();
                    }
                    return;
                }
                _value = value;
                //if (hasMaxValue && _value > maxValue)
                //{
                //    _value = maxValue;
                //    return;
                //}
                CallDataChangedEvent();
                Save();
            }
        }

        #region Unity Calls

        public void SetLastUpdateTime(DateTime dateTime)
        {
            _lastUpdateTime = dateTime;
            Save();
        }

        public DateTime GetLastUpdateTime()
        {
            return _lastUpdateTime;
        }

        protected override void OnEnable()
        {
#if UNITY_EDITOR
            SetInitialValues();
#endif
            base.OnEnable();
        }

        protected override void Awake()
        {
#if !UNITY_EDITOR
        SetInitialValues();
#endif
            base.Awake();
        }

        #endregion Unity Calls

        public void ResetValue()
        {
            _value = initialValue;
        }

        #region Private Varibales

        private void SetInitialValues()
        {
            if (loaded)
            {
                return;
            }

            ResetValue();
        }

        #endregion Private Varibales
    }
}