using DG.Tweening;
using TopCore;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     AsyncPooler v.1.0.0 | 19.01.2024
    ///     Анимация поворота + масштаба
    /// </summary>
    [CreateAssetMenu(menuName = "Data/TopCore/RectAnimator/RectAnimatorScaleAndRotate")]
    public class RectAnimatorScaleAndRotate : RectAnimator
    {
        #region Inner Classes

        public enum Direction
        {
            None = 0,
            Left = 1,
            Right = 2,
            Top = 3,
            Bottom = 4
        }

        #endregion Inner Classes

        public TweenSettings scaleTween;
        public TweenSettings rotateTween;

        public override void Show(RectTransform rectTransform, float delay = 0f, bool instant = false)
        {
            var originScale = GetData(rectTransform).originScale;
            var originRotation = GetData(rectTransform).originRotation;
            rectTransform.DOKill();
            rectTransform.gameObject.SetActive(true);
            if (instant)
            {
                rectTransform.localScale = GetData(rectTransform).originScale;
                rectTransform.localEulerAngles = GetData(rectTransform).originRotation;
                return;
            }

            rectTransform.localScale = scaleTween.value;
            rectTransform.localEulerAngles = rotateTween.value;

            var sequence = DOTween.Sequence();
            sequence.Insert(0, rectTransform.DOScale(originScale, scaleTween.duration).SetEase(scaleTween.ease).SetDelay(delay + scaleTween.delay));
            sequence.Insert(0, rectTransform.DOLocalRotate(originRotation, rotateTween.duration).SetEase(rotateTween.ease).SetDelay(delay + rotateTween.delay));

            sequence.SetUpdate(true).OnComplete(() => CallOnShowComplete(rectTransform));
        }

        public override void Hide(RectTransform rectTransform, float delay = 0f, bool instant = false)
        {
            rectTransform.DOKill();
            if (instant)
            {
                rectTransform.gameObject.SetActive(false);
            }
            else
            {
                var originScale = GetData(rectTransform).originScale;
                var originRotation = GetData(rectTransform).originRotation;

                rectTransform.localScale = originScale;
                rectTransform.localEulerAngles = originRotation;

                var sequence = DOTween.Sequence();
                sequence.Insert(0, rectTransform.DOScale(scaleTween.value, scaleTween.duration).SetEase(scaleTween.ease).SetDelay(delay + scaleTween.delay));
                sequence.Insert(0, rectTransform.DOLocalRotate(rotateTween.value, rotateTween.duration).SetEase(rotateTween.ease).SetDelay(delay + rotateTween.delay));

                sequence.SetUpdate(true).OnComplete(() => CallOnHideComplete(rectTransform));
            }
        }

        public override void Kill(RectTransform rectTransform)
        {
            GetData(rectTransform).sequence.Kill();
        }
    }
}