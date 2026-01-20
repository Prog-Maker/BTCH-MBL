using DG.Tweening;
using System;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     AsyncPooler v.1.0.0 | 19.01.2024
    ///     Анимация фейда
    /// </summary>
    [CreateAssetMenu(menuName = "Data/TopCore/RectAnimator/RectAnimatorFade")]
    public class RectAnimatorFade : RectAnimator
    {
        public TweenSettings tween;

        public override void Prepare(RectTransform aRectTransform)
        {
            base.Prepare(aRectTransform);
            var canvasGroup = aRectTransform.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                throw new NullReferenceException("CanvasGroup required on animated rect");
            }

            GetData(aRectTransform).originPosition = aRectTransform.localPosition;
            GetData(aRectTransform).canvasGroup = canvasGroup;
        }

        public override void Show(RectTransform rectTransform, float delay = 0f, bool instant = false)
        {
            var canvasGroup = rectTransform.GetComponent<CanvasGroup>();
            if (isVisible)
            {
                return;
            }

            isVisible = true;
            canvasGroup.DOKill();
            rectTransform.gameObject.SetActive(true);
            if (instant)
            {
                canvasGroup.alpha = tween.floatValue;
                return;
            }

            rectTransform.gameObject.SetActive(true);
            canvasGroup.alpha = 0f;
            canvasGroup.DOFade(tween.floatValue, tween.duration).SetEase(tween.ease).SetDelay(delay).OnComplete(() => CallOnShowComplete(rectTransform));
        }

        public override void Hide(RectTransform rectTransform, float delay = 0f, bool instant = false)
        {
            var canvasGroup = rectTransform.GetComponent<CanvasGroup>();
            if (!isVisible)
            {
                return;
            }

            isVisible = false;
            canvasGroup.DOKill();
            if (instant)
            {
                rectTransform.gameObject.SetActive(false);
            }
            else
            {
                canvasGroup.DOFade(0f, tween.duration).SetEase(tween.ease).SetDelay(delay).OnComplete(() =>
                {
                    rectTransform.gameObject.SetActive(false);
                    CallOnHideComplete(rectTransform);
                });
            }
        }

        public override void Kill(RectTransform rectTransform)
        {
            var canvasGroup = rectTransform.GetComponent<CanvasGroup>();
            canvasGroup.DOKill();
        }
    }
}