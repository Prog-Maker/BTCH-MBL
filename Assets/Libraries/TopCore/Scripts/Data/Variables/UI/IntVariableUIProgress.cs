using DG.Tweening;
using UnityEngine.UI;

namespace TopCore
{
    public class IntVariableUIProgress : IntVariableUI
    {
        private const float CHANGE_DURATION = 0.3f;
        public Image progressImage;
        public int maxValue;

        protected override void UpdateUI()
        {
            float fillAmount = (float)intVariable.value / maxValue;
            progressImage.DOFillAmount(fillAmount, CHANGE_DURATION).SetEase(Ease.InSine);
        }
    }
}