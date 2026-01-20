using DG.Tweening;
using UnityEngine;

namespace TopCore
{
    /// <summary>
    /// TweenMove v.1.0.1 | 18.01.2024
    /// Скрипт для масштабирования объекта через DOTween
    /// </summary>
    public class TweenScale : TweenBase
    {
        public Vector3 from = Vector3.one;
        public Vector3 to = new(1.2f,1.2f,1.2f);


        protected override void StartTween()
        {
            transform.localScale = from;
            if (loop)
            {
                transform.DOScale(to, duration).SetEase(ease).SetDelay(startDelay).SetLoops(-1, loopType).SetUpdate(ignoreTimeScale);
            }
            else
            {
                transform.DOScale(to, duration).SetEase(ease).SetDelay(startDelay).SetUpdate(ignoreTimeScale);
            }
        }
    }
}