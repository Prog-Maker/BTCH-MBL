using TMPro;
using UnityEngine;

namespace TopCore
{
    public class IntVariableUIText : IntVariableUI
    {
        public bool rounded;
        [SerializeField] protected TMP_Text countText;

        protected override void UpdateUI()
        {

            countText.text = rounded ? intVariable.value.Round() : intVariable.value.ToString();
        }
    }
}