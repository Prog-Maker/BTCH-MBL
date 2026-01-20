using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using UnityEngine;

namespace TopCore.TweenAnimator
{
    [CreateAssetMenu(fileName = "ShowHideMoveJobData", menuName = "Data/TopCore/Jobs/TweenAnimations/ShowHideMoveJobData")]
    public class ShowHideMoveJobData : TweenAnimationJobData
    {
        public override string hintText => "Уменьшаем, приближаем и  немного подбрасываем вверх. Пример коробка в которую залетаю объекты и она трясется.";

        public float fadeFrom;
        public TweenSettings fadeTween;
        public Vector3 initialOffset;
        public TweenSettings moveTween;

        public override T GetJob<T>(RectTransform aRectTransform, int executionOrder = 0)
        {
            var job = new ShowHideMoveJob(this, aRectTransform, executionOrder);
            return (T)(object)job;
        }
    }

    public class ShowHideMoveJob : TweenAnimationJob
    {
        private readonly ShowHideMoveJobData _jobData;

        public ShowHideMoveJob(ShowHideMoveJobData jobData, RectTransform rectTransform, int executionOrder) : base(rectTransform, executionOrder)
        {
            _jobData = jobData;
        }

        public override async UniTask ExecuteAsync(bool instant = false, float delay = 0, CancellationToken cancellationToken = default)
        {
            sequence?.Kill();
            if (instant)
            {
                rectTransform.anchoredPosition = _jobData.moveTween.value;
                animationData.canvasGroup.alpha = _jobData.fadeTween.floatValue;
                rectTransform.gameObject.SetActive(true);
            }
            else
            {
                rectTransform.gameObject.SetActive(true);

                rectTransform.anchoredPosition = _jobData.initialOffset;
                animationData.canvasGroup.alpha = _jobData.fadeFrom;

                sequence = DOTween.Sequence();
                _ = sequence.Append(rectTransform.DOAnchorPos(_jobData.moveTween.value, _jobData.moveTween.duration).SetEase(_jobData.moveTween.ease).SetDelay(delay + _jobData.moveTween.delay));

                _ = sequence.Insert(0, animationData.canvasGroup.DOFade(_jobData.fadeTween.floatValue, _jobData.fadeTween.duration).SetRelative().SetEase(_jobData.fadeTween.ease).SetDelay(delay + _jobData.fadeTween.delay));

                _ = sequence.SetUpdate(true);
                await sequence;//.WithCancellation(cancellationToken);
            }
        }
    }
}