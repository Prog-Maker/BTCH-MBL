using DG.Tweening;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    ///     TweenMove v.1.0.1 | 18.01.2024
    ///     Скрипт для поворота объекта через DOTween
    /// </summary>
    public class TweenRotate : TweenBase
    {
        [Header("Rotate")]
        public Vector3 from;
        public Vector3 to;
        public RotateMode rotateMode = RotateMode.Fast;

        protected override void StartTween()
        {
            transform.localRotation = Quaternion.Euler(from);
            if (loop)
            {
                transform.DOLocalRotate(to, duration, rotateMode)
                         .SetEase(ease)
                         .SetDelay(useStartDelayRange ? startDelayRange.GetRandom() : startDelay)
                         .SetLoops(-1, loopType)
                         .SetUpdate(ignoreTimeScale);
            }
            else
            {
                transform.DOLocalRotate(to, duration, RotateMode.FastBeyond360)
                         .SetEase(ease)
                         .SetDelay(useStartDelayRange ? startDelayRange.GetRandom() : startDelay)
                         .SetUpdate(ignoreTimeScale);
            }
        }
    }
}