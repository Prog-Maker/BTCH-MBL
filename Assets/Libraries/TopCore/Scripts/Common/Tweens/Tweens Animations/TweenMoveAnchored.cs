using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    /// TweenMove v.1.0.1 | 18.01.2024
    /// Скрипт для движения UI объекта через DOTween
    /// </summary>
    public class TweenMoveAnchored : TweenBase
    {
        #region Inner Classes

        public enum MoveType
        {
            Distance,
            Position
        }

        #endregion Inner Classes

        [Header("Anchored Move")]
        public MoveType moveType;
        public Vector3 value = new(0f, 0f, 0f);

        private Vector3 _position;
        private RectTransform rectTransform => (RectTransform)transform;

        protected override void SetInitialReferences()
        {
            base.SetInitialReferences();
            _position = rectTransform.anchoredPosition;
        }

        protected override void StartTween()
        {
            var tween = rectTransform.DOAnchorPos(value, duration).SetEase(ease).SetDelay(startDelay).SetUpdate(ignoreTimeScale);
            if (moveType == MoveType.Distance)
            {
                tween.SetRelative();
            }

            if (loop)
            {
                tween.SetLoops(loopsCount, loopType);
            }
        }

        protected override void ResetObject()
        {
            base.ResetObject();
            rectTransform.anchoredPosition = _position;
        }

#if UNITY_EDITOR

        [Button]
        private void GetPosition()
        {
            value = rectTransform.anchoredPosition;
        }

#endif
    }
}