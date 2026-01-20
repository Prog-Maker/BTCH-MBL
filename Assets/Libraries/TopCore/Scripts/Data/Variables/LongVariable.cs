using System;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    [CreateAssetMenu(menuName = "Data/TopCore/Variables/Long Variable")]
    public class LongVariable : SaveableScriptable
    {
        public event Action OnValueChanged;

        public bool hasMaxValue;
        [AllowNesting] [ShowIf("hasMaxValue")] public long maxValue;

        [SerializeField] protected long initialValue;

        [NonSerialized] [SaveableField("value")] private long _value;

        public long value
        {
            get => _value;
            set
            {
                _value = value;
                OnValueChanged?.Invoke();
                Save();
            }
        }

        #region Unity Calls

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

        #region Private Variables

        private void SetInitialValues()
        {
            if (loaded)
            {
                return;
            }

            ResetValue();
        }

        #endregion Private Variables
    }
}