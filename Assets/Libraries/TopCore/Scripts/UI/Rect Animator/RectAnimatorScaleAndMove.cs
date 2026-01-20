using System;
using DG.Tweening;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     AsyncPooler v.1.0.0 | 19.01.2024
    ///     Анимация поворота + движение
    /// </summary>
    [CreateAssetMenu(fileName = "RectAnimatorScaleAndMove", menuName =  "Data/TopCore/RectAnimator/RectAnimatorScaleAndMove")]
    public class RectAnimatorScaleAndMove : RectAnimator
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
        public TweenSettings moveTween;

        public override void Prepare(RectTransform aRectTransform)
        {
            base.Prepare(aRectTransform);
            GetData(aRectTransform).originPosition = aRectTransform.anchoredPosition;
            GetData(aRectTransform).originScale =  aRectTransform.localScale;;
            Debug.Log($"RectAnimatorScaleAndMove: Prepare rectTransform = {aRectTransform.gameObject.name}");
        }

        public override void Show(RectTransform rectTransform, float delay = 0f, bool instant = false)
        {
            Debug.Log($"RectAnimatorScaleAndMove: Show rectTransform = {rectTransform.gameObject.name}");
            var originScale = GetData(rectTransform).originScale;
            var originPosition = GetData(rectTransform).originPosition;
            Kill(rectTransform);

            rectTransform.gameObject.SetActive(true);
            if (instant)
            {
                rectTransform.localScale = originScale;
                rectTransform.anchoredPosition = originPosition;
                return;
            }

            rectTransform.anchoredPosition = originPosition + moveTween.value;
            rectTransform.localScale = scaleTween.value;

            var sequence = DOTween.Sequence();
            sequence.Insert(0, rectTransform.DOScale(originScale, scaleTween.duration).SetEase(scaleTween.ease).SetDelay(delay + scaleTween.delay));
            sequence.Insert(0, rectTransform.DOAnchorPos(originPosition, moveTween.duration).SetEase(moveTween.ease).SetDelay(delay + moveTween.delay));

            sequence.OnComplete(() => CallOnShowComplete(rectTransform));
            GetData(rectTransform).sequence = sequence;
        }

        public override void Hide(RectTransform rectTransform, float delay = 0f, bool instant = false)
        {
            Kill(rectTransform);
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
                sequence.Insert(0, rectTransform.DOAnchorPos(moveTween.value, moveTween.duration).SetEase(moveTween.ease).SetDelay(delay + moveTween.delay));

                sequence.OnComplete(() => CallOnHideComplete(rectTransform));
                GetData(rectTransform).sequence = sequence;
            }
        }

        public override void Kill(RectTransform rectTransform)
        {
            GetData(rectTransform).sequence.Kill();
        }
    }
}