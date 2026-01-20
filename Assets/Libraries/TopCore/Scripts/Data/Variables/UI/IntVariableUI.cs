using UnityEngine;
using UnityEngine.UI;

namespace TopCore
{
    public class IntVariableUI : MonoBehaviour
    {
        public CurrencyNameEnum currencyName;
        public IntVariable intVariable;
        public Image icon;

        private void OnEnable()
        {
            intVariable.EventDataChanged += UpdateUI;
            UpdateUI();
        }

        private void OnDisable()
        {
            intVariable.EventDataChanged -= UpdateUI;
        }

        protected virtual void UpdateUI() { }
    }
}