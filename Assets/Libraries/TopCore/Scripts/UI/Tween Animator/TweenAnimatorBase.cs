using System.Threading;
using Anthill.Inject;
using NaughtyAttributes;
using UnityEngine;
using UnityEngine.Serialization;

namespace TopCore.TweenAnimator
{
    public class TweenAnimatorBase : MonoBehaviour
    {
        public RectTransform animationRect;
        public TweenAnimationJobData tweenAnimationJobData;
        public bool playFeedback;
        [ShowIf(nameof(playFeedback))] public Feedback feedback;

        public bool playParticle;
        [ShowIf(nameof(playParticle))] public ParticleSystem particle;

        [Inject] protected FeedbackController feedbackController;
        protected TweenAnimationJob tweenAnimationJob;
        protected readonly CancellationTokenSource tokenSource = new();

        #region Unity Calls

        protected virtual void Awake()
        {
            this.InjectMono();
            tweenAnimationJob = tweenAnimationJobData.GetJob<TweenAnimationJob>(animationRect);
        }

        private void OnDisable()
        {
            tokenSource.Cancel();
        }
#if UNITY_EDITOR
        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.S))
            {
                ExecuteDebug();
            }
        }
#endif
        #endregion Unity Calls

        protected virtual void ExecuteDebug()
        {

        }
    }
}