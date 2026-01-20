using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace TopCore
{
    /// <summary>
    ///     TweenMove v.1.0.1 | 18.01.2024
    ///     Скрипт для фейда объекта через DOTween
    /// </summary>
    public class TweenFade : TweenBase
    {
        [Header("Fade")]
        public float value;

        private Image _image;
        private CanvasGroup _canvasGroup;
        private float _alpha;

        protected override void SetInitialReferences()
        {
            base.SetInitialReferences();
            _image = GetComponent<Image>();
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_image != null)
            {
                _alpha = _image.color.a;
            }
            else if (_canvasGroup != null)
            {
                _alpha = _canvasGroup.alpha;
            }
        }

        protected override void ResetObject()
        {
            base.ResetObject();
            if (_image != null)
            {
                _image.DOKill();
                _image.SetAlpha(_alpha);
            }
            else if (_canvasGroup != null)
            {
                _canvasGroup.DOKill();
                _canvasGroup.alpha = _alpha;
            }
        }

        protected override void StartTween()
        {
            if (_image != null)
            {
                StartTweenImage();
            }
            else if (_canvasGroup != null)
            {
                StartTweenCanvasGroup();
            }
        }

        private void StartTweenImage()
        {
            var tween = _image.DOFade(value, duration).SetEase(ease).SetDelay(startDelay).SetUpdate(ignoreTimeScale);

            if (loop)
            {
                tween.SetLoops(loopsCount, loopType);
            }
        }

        private void StartTweenCanvasGroup()
        {
            var tween = _canvasGroup.DOFade(value, duration).SetEase(ease).SetDelay(startDelay).SetUpdate(ignoreTimeScale);

            if (loop)
            {
                tween.SetLoops(loopsCount, loopType);
            }
        }
    }
}