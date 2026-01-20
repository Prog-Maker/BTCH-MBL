using UnityEngine;
using UnityEngine.UI;

namespace TopCore
{
    public class IntVariableUIIcon : IntVariableUI
    {
        public Image image;
        public Sprite[] icons;

        protected override void UpdateUI()
        {
            if (icons.Length == 0)
            {
                image.sprite = null;
                return;
            }

            image.sprite = intVariable.value >= icons.Length ? icons[icons.Length - 1] : icons[intVariable.value];
        }
    }
}