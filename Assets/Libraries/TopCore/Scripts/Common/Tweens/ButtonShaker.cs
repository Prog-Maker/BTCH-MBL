using DG.Tweening;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     TweenSettings v.1.0.0 | 02.03.2024
    ///     Класс для тряски кнопки
    /// </summary>
    public class ButtonShaker : MonoBehaviour
    {
        public TweenSettings moveTween = new(0.1f, new Vector3(0f, 30f, 0f), 0f, true, LoopType.Yoyo, 2, Ease.InSine);
        public Vector2 rotateRange = new(-4f, 4f);
        public TweenSettings rotateTween = new(0.1f, Vector3.zero, 0f, true, LoopType.Yoyo, 2, Ease.InSine);
        public TweenSettings scaleTween = new(0.1f, new Vector3(1.05f, 1.05f, 1.05f), 0f, true, LoopType.Yoyo, 2, Ease.InSine);

        private RectTransform _rectTransform;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void Shake()
        {
            _rectTransform.DOKill(true);
            _rectTransform.DoAnchorPos(moveTween.value, moveTween);
            var rotate = new Vector3(_rectTransform.localRotation.x, _rectTransform.localRotation.y, rotateRange.GetRandom());
            _rectTransform.DoLocalRotate(rotate, rotateTween);
            _rectTransform.DoScale(scaleTween.value, scaleTween);
        }
    }
}