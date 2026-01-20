using DG.Tweening;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    /// TweenMove v.1.0.1 | 18.01.2024
    /// Скрипт для движения объекта через DOTween
    /// </summary>
    public class TweenMove : TweenBase
    {
        [Header("Move")]
        public Vector3 distance = new(0f, 1f, 0f);

        protected override void StartTween()
        {
            var to = transform.localPosition + distance;
            var tween = transform.DOLocalMove(to, duration).SetEase(ease).SetDelay(startDelay).SetUpdate(ignoreTimeScale);
            if (loop)
            {
                tween.SetLoops(loopsCount, loopType);
            }

            if (relative)
            {
                tween.SetRelative();
            }
        }
    }
}