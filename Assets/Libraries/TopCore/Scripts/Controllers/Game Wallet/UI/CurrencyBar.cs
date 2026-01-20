using DG.Tweening;
using UnityEngine;

namespace TopCore
{
    public class CurrencyBar : MonoBehaviour
    {
        public CanvasGroup canvasGroup;
        public TweenSettings showHideSettings;
        public IntVariableUIEffect[] currencyVariables;

        private void Awake()
        {
            GameWallet.SetCurrencyVariables(currencyVariables);
        }

        public void Show(bool instant, float delay = 0f)
        {
            if (instant)
            {
                gameObject.SetActive(true);
            }
            else
            {
                gameObject.SetActive(true);
                canvasGroup.DOKill();
                canvasGroup.alpha = 0f;
                canvasGroup.DoFade(1f, showHideSettings).SetDelay(delay);
            }
            ((RectTransform)transform).RefreshCanvas();
            ((RectTransform)transform).RefreshHierarchySize();
        }

        public void Hide(bool instant, float delay = 0f)
        {
            if (instant)
            {
                gameObject.SetActive(false);
            }
            else
            {
                gameObject.SetActive(true);
                canvasGroup.DOKill();
                canvasGroup.DoFade(0f, showHideSettings).SetDelay(delay).OnComplete(() => gameObject.SetActive(false));
            }
        }
    }
}