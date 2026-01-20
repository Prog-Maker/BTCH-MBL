using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using NaughtyAttributes;
using UnityEngine;

namespace TopCore.TweenAnimator
{
    [CreateAssetMenu(fileName = "CollectJobData", menuName = "Data/TopCore/Jobs/TweenAnimations/CollectJobData")]
    public class CollectJobData : TweenAnimationJobData
    {
        #region Inner Classes

        public enum AnimationType
        {
            None,
            Move,
            Jump,
            Scale,
            Rotate,
            Fade
        }

        [Serializable]
        public class Animation
        {
            public bool isEnabled;
            public AnimationType animationType;
            public TweenSettings tween;
            [ShowIf(nameof(animationType), AnimationType.Jump)] [AllowNesting] public int numJumps;
            [ShowIf(nameof(animationType), AnimationType.Jump)] [AllowNesting] public int jumpPower;
        }

        #endregion Inner Classes

        public override string hintText => "Универсальный аниматор для сбора. Тоесть перемещения элемента с 1 точки в другую.";
        public Animation[] animations;

        public override T GetJob<T>(RectTransform aRectTransform, int executionOrder = 0)
        {
            var job = new CollectJob(this, aRectTransform, executionOrder);
            return (T)(object)job;
        }
    }

    public class CollectJob : TweenAnimationJob
    {
        private readonly CollectJobData _jobData;
        private Transform _target;

        public CollectJob(CollectJobData jobData, RectTransform rectTransform, int executionOrder) : base(rectTransform, executionOrder)
        {
            _jobData = jobData;
        }

        public override TweenAnimationJob Initialize<T>(T initData)
        {
            _target = (Transform)(object)initData;
            return this;
        }

        public override async UniTask ExecuteAsync(bool instant = false, float delay = 0, CancellationToken cancellationToken = default)
        {
            sequence?.Kill();
            if (instant)
            {
                rectTransform.gameObject.SetActive(false);
            }
            else
            {
                sequence = DOTween.Sequence();
                foreach (var animation in _jobData.animations)
                {
                    if (!animation.isEnabled)
                    {
                        continue;
                    }
                    switch (animation.animationType)
                    {
                        case CollectJobData.AnimationType.None:
                            break;

                        case CollectJobData.AnimationType.Move:
                            _ = sequence.Insert(0, rectTransform.DOMove(_target.position, animation.tween.duration)
                                                                .SetEase(animation.tween.ease)
                                                                //.SetLoops(animation.tween.loopsCount, animation.tween.loopType)
                                                                .SetDelay(delay + animation.tween.delay));
                            break;

                        case CollectJobData.AnimationType.Jump:
                            _ = sequence.Insert(0, rectTransform.DOJump(_target.position, animation.jumpPower, animation.numJumps, animation.tween.duration)
                                                                .SetEase(animation.tween.ease)
                                                                //.SetLoops(animation.tween.loopsCount, animation.tween.loopType)
                                                                .SetDelay(delay + animation.tween.delay));
                            break;

                        case CollectJobData.AnimationType.Scale:
                            _ = sequence.Insert(0, rectTransform.DOScale(animation.tween.value, animation.tween.duration)
                                                                .SetEase(animation.tween.ease)
                                                                //.SetLoops(animation.tween.loopsCount, animation.tween.loopType)
                                                                .SetDelay(delay + animation.tween.delay));
                            break;

                        case CollectJobData.AnimationType.Rotate:
                            _ = sequence.Insert(0, rectTransform.DORotate(animation.tween.value, animation.tween.duration)
                                                                .SetEase(animation.tween.ease)
                                                                //.SetLoops(animation.tween.loopsCount, animation.tween.loopType)
                                                                .SetDelay(delay + animation.tween.delay));
                            break;

                        case CollectJobData.AnimationType.Fade:
                            _ = sequence.Insert(0, animationData.canvasGroup.DOFade(animation.tween.floatValue, animation.tween.duration)
                                                                .SetEase(animation.tween.ease)
                                                                //.SetLoops(animation.tween.loopsCount, animation.tween.loopType)
                                                                .SetDelay(delay + animation.tween.delay));
                            break;

                        default:
                            throw new ArgumentOutOfRangeException();
                    }
                }

                _ = sequence.SetUpdate(true);
                await sequence.WithCancellation(cancellationToken);
            }
        }
    }
}