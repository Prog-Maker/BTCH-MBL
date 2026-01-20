using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

namespace TopCore.TweenAnimator
{
    public abstract class TweenAnimationJob : Job
    {
        #region Inner Classes

        public class AnimationData
        {
            public Vector3 originPosition;
            public Vector3 originLocalPosition;
            public Vector2 originAnchoredPosition;
            public Vector3 originScale;
            public Vector3 originRotation;

            public CanvasGroup canvasGroup;
            public Sequence sequence;

            public AnimationData(RectTransform rectTransform)
            {
                originPosition = rectTransform.position;
                originLocalPosition = rectTransform.localPosition;
                originAnchoredPosition = rectTransform.anchoredPosition;
                originScale = rectTransform.localScale;
                originRotation = rectTransform.localEulerAngles;
                canvasGroup = rectTransform.GetComponent<CanvasGroup>();
            }

        }

        #endregion Inner Classes

        protected RectTransform rectTransform;
        protected Sequence sequence;
        public AnimationData animationData { get; }

        protected TweenAnimationJob(RectTransform rectTransform, int executionOrder) : base(executionOrder)
        {
            animationData = new AnimationData(rectTransform);
            this.rectTransform = rectTransform;
        }

        public virtual TweenAnimationJob Initialize<T>(T initData)
        {
            return this;
        }

        public abstract UniTask ExecuteAsync(bool instant = false, float delay = 0, CancellationToken cancellationToken = default);

        public override UniTask ExecuteAsync(CancellationToken cancellationToken = default)
        {
            throw new System.NotImplementedException();
        }
    }
}