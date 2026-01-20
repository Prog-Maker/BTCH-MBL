using System;
using DG.Tweening;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     AsyncPooler v.1.0.0 | 19.01.2024
    ///     Анимация движения (slide)
    /// </summary>
    [CreateAssetMenu(menuName = "Data/TopCore/RectAnimator/RectAnimatorSlide")]
    public class RectAnimatorSlide : RectAnimator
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

        public TweenSettings tween;
        public Direction direction;

        public override void Prepare(RectTransform aRectTransform)
        {
            base.Prepare(aRectTransform);
            GetData(aRectTransform).originPosition = aRectTransform.localPosition;
        }

        public override void Show(RectTransform rectTransform, float delay = 0f, bool instant = false)
        {
            var originPosition = GetData(rectTransform).originPosition;
            rectTransform.DOKill();
            rectTransform.gameObject.SetActive(true);
            if (instant)
            {
                rectTransform.anchoredPosition = originPosition;
                return;
            }

            rectTransform.anchoredPosition = GetStartPosition(rectTransform);
            rectTransform.DOAnchorPos(originPosition, tween.duration).SetEase(tween.ease).SetDelay(delay).OnComplete(() => CallOnShowComplete(rectTransform));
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
                rectTransform.anchoredPosition = GetData(rectTransform).originPosition;
                var targetPos = GetEndPosition(rectTransform);
                rectTransform.DOAnchorPos(targetPos, tween.duration).SetEase(tween.ease).SetDelay(delay).OnComplete(() =>
                {
                    rectTransform.gameObject.SetActive(false);
                    CallOnHideComplete(rectTransform);
                });
            }
        }

        #region Private Variables

        public Vector3 GetStartPosition(RectTransform rectTransform)
        {
            var size = rectTransform.rect.size;
            if (size == Vector2.zero)
            {
                size = rectTransform.sizeDelta;
            }

            var originPosition = GetData(rectTransform).originPosition;
            switch (direction)
            {
                case Direction.None:
                    return originPosition;

                case Direction.Left:
                    return originPosition + new Vector3(size.x, 0f);

                case Direction.Right:
                    return originPosition + new Vector3(-size.x, 0f);

                case Direction.Top:
                    return originPosition + new Vector3(0f, size.y);

                case Direction.Bottom:
                    return originPosition + new Vector3(0f, -size.y);

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public Vector3 GetEndPosition(RectTransform rectTransform)
        {
            var size = rectTransform.rect.size;
            if (size == Vector2.zero)
            {
                size = rectTransform.sizeDelta;
            }

            var originPosition = GetData(rectTransform).originPosition;
            switch (direction)
            {
                case Direction.None:
                    return originPosition;

                case Direction.Left:
                    return originPosition + new Vector3(-size.x, 0f);

                case Direction.Right:
                    return originPosition + new Vector3(size.x, 0f);

                case Direction.Top:
                    return originPosition + new Vector3(0f, -size.y);

                case Direction.Bottom:
                    return originPosition + new Vector3(0f, size.y);

                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        public override void Kill(RectTransform rectTransform)
        {
            rectTransform.DOKill();
        }
        #endregion Private Variables
    }
}