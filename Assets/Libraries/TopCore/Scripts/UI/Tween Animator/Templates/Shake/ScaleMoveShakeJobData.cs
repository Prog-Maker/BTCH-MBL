using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using UnityEngine;

namespace TopCore.TweenAnimator
{
    [CreateAssetMenu(fileName = "ScaleMoveShakeJobData", menuName = "Data/TopCore/Jobs/TweenAnimations/ScaleMoveShakeJobData")]
    public class ScaleMoveShakeJobData : TweenAnimationJobData
    {
        public override string hintText => "Уменьшаем, приближаем и  немного подбрасываем вверх. Пример коробка в которую залетаю объекты и она трясется.";

        public TweenSettings scaleTween;
        public TweenSettings moveTween;

        public override T GetJob<T>(RectTransform aRectTransform, int executionOrder = 0)
        {
            var job = new ScaleMoveShakeJob(this, aRectTransform, executionOrder);
            return (T)(object)job;
        }
    }

    public class ScaleMoveShakeJob : TweenAnimationJob
    {
        private readonly ScaleMoveShakeJobData _jobData;

        public ScaleMoveShakeJob(ScaleMoveShakeJobData jobData, RectTransform rectTransform, int executionOrder) : base(rectTransform, executionOrder)
        {
            _jobData = jobData;
        }

        public override async UniTask ExecuteAsync(bool instant = false, float delay = 0, CancellationToken cancellationToken = default)
        {
            sequence?.Kill();
            if (instant)
            {
                rectTransform.localScale = animationData.originScale;
                rectTransform.anchoredPosition = animationData.originAnchoredPosition;
                rectTransform.gameObject.SetActive(true);
            }
            else
            {
                rectTransform.gameObject.SetActive(true);

                rectTransform.localScale = animationData.originScale;
                rectTransform.anchoredPosition = animationData.originAnchoredPosition;

                sequence = DOTween.Sequence();
                _ = sequence.Append(rectTransform.DOScale(_jobData.scaleTween.value, _jobData.scaleTween.duration).SetEase(_jobData.scaleTween.ease).SetLoops(_jobData.scaleTween.loopsCount, _jobData.scaleTween.loopType)
                                               .SetDelay(delay + _jobData.scaleTween.delay));

                _ = sequence.Insert(0, rectTransform.DOAnchorPos(_jobData.moveTween.value, _jobData.moveTween.duration).SetRelative().SetEase(_jobData.moveTween.ease).SetLoops(_jobData.moveTween.loopsCount, _jobData.moveTween.loopType)
                                               .SetDelay(delay + _jobData.moveTween.delay));

                _ = sequence.SetUpdate(true);
                await sequence;//.WithCancellation(cancellationToken);
            }
        }
    }
}