using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Threading;
using UnityEngine;

namespace TopCore.TweenAnimator
{
    [CreateAssetMenu(fileName = "ShowHideRotateJobData", menuName = "Data/TopCore/Jobs/TweenAnimations/ShowHideRotateJobData")]
    public class ShowHideRotateJobData : TweenAnimationJobData
    {
        public override string hintText => "Уменьшаем, приближаем и  немного подбрасываем вверх. Пример коробка в которую залетаю объекты и она трясется.";

        public float fadeFrom;
        public TweenSettings fadeTween;
        public Vector3 rotateFrom;
        public TweenSettings rotateTween;

        public override T GetJob<T>(RectTransform aRectTransform, int executionOrder = 0)
        {
            var job = new ShowHideRotateJob(this, aRectTransform, executionOrder);
            return (T)(object)job;
        }
    }

    public class ShowHideRotateJob : TweenAnimationJob
    {
        private readonly ShowHideRotateJobData _jobData;

        public ShowHideRotateJob(ShowHideRotateJobData jobData, RectTransform rectTransform, int executionOrder) : base(rectTransform, executionOrder)
        {
            _jobData = jobData;
        }

        public override async UniTask ExecuteAsync(bool instant = false, float delay = 0, CancellationToken cancellationToken = default)
        {
            sequence?.Kill();
            if (instant)
            {
                rectTransform.anchoredPosition = animationData.originAnchoredPosition;
                rectTransform.localEulerAngles = _jobData.rotateTween.value;
                animationData.canvasGroup.alpha = _jobData.fadeTween.floatValue;
                rectTransform.gameObject.SetActive(true);
            }
            else
            {
                rectTransform.gameObject.SetActive(true);

                rectTransform.anchoredPosition = animationData.originAnchoredPosition;
                rectTransform.localEulerAngles = _jobData.rotateFrom;
                animationData.canvasGroup.alpha = _jobData.fadeFrom;

                sequence = DOTween.Sequence();
                _ = sequence.Append(rectTransform.DOLocalRotate(_jobData.rotateTween.value, _jobData.rotateTween.duration).SetEase(_jobData.rotateTween.ease).SetDelay(delay + _jobData.rotateTween.delay));

                _ = sequence.Insert(0, animationData.canvasGroup.DOFade(_jobData.fadeTween.floatValue, _jobData.fadeTween.duration).SetRelative().SetEase(_jobData.fadeTween.ease).SetDelay(delay + _jobData.fadeTween.delay));

                _ = sequence.SetUpdate(true);
                await sequence;//.WithCancellation(cancellationToken);
            }
        }
    }
}